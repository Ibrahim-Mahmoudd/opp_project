using project.Models;
using project.Services.Interface;
using Microsoft.EntityFrameworkCore;
using project.Data;
using System.Data;
using System.Globalization;


namespace project.Services.Implementation;

public class StockTransferService : IStockTransferService
{
    private readonly PosDbContext _dbContext;

    public StockTransferService(PosDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void CreateStockTransfer(Stock_Tran transfer)
    {
        var details = transfer.Trans_Details?
            .Where(detail => detail.P_Id > 0 && detail.Quantity > 0m)
            .ToList() ?? new List<Trans_Detail>();
        if (details.Count == 0)
        {
            throw new InvalidOperationException("Add at least one valid product with a quantity greater than zero.");
        }

        using var transaction = _dbContext.Database.BeginTransaction(IsolationLevel.Serializable);
        transfer.Trans_Id = 0;
        if (transfer.Trans_Date == default)
        {
            throw new InvalidOperationException("A valid transfer date is required.");
        }
        var sourcePurchase = _dbContext.Purchases
            .Include(purchase => purchase.B_IdNavigation)
            .SingleOrDefault(purchase => purchase.P_Id == transfer.From_B_Id)
            ?? throw new InvalidOperationException("Source purchase not found.");
        if (!string.Equals(sourcePurchase.Status, "Completed", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("A stock transfer can only use a completed purchase.");
        }

        if (!sourcePurchase.B_Id.HasValue)
        {
            throw new InvalidOperationException("Source purchase has no branch assigned.");
        }

        if (sourcePurchase.B_Id.Value == transfer.To_B_Id)
        {
            throw new InvalidOperationException("Source and destination branches must be different.");
        }

        if (!_dbContext.Branches.Any(branch => branch.B_Id == transfer.To_B_Id))
        {
            throw new InvalidOperationException("Destination branch not found.");
        }

        var productIds = details.Select(detail => detail.P_Id).Distinct().ToList();
        var purchaseDetails = _dbContext.Purchase_Details
            .Where(detail => detail.Purchase_P_Id == transfer.From_B_Id && productIds.Contains(detail.Product_P_Id))
            .ToList()
            .GroupBy(detail => detail.Product_P_Id)
            .ToDictionary(group => group.Key, group => group.First());
        if (productIds.Any(productId => !purchaseDetails.ContainsKey(productId)))
        {
            throw new InvalidOperationException("Every transfer product must be included in the source purchase.");
        }

        var quantitiesByProduct = details
            .GroupBy(detail => detail.P_Id)
            .ToDictionary(group => group.Key, group => group.Sum(detail => detail.Quantity));
        var sourceInventory = _dbContext.Inventories
            .Where(item => item.B_Id == sourcePurchase.B_Id.Value && productIds.Contains(item.P_Id))
            .ToDictionary(item => item.P_Id);
        foreach (var (productId, quantity) in quantitiesByProduct)
        {
            if (!sourceInventory.TryGetValue(productId, out var inventory) || inventory.Quantity < quantity)
            {
                throw new InvalidOperationException($"Insufficient source-branch stock for product #{productId}.");
            }
        }

        foreach (var detail in details)
        {
            detail.TD_Id = 0;
            detail.Trans_Id = 0;
            detail.Unit_Cost = purchaseDetails[detail.P_Id].Cost_Price;
            detail.Trans = transfer;
        }

        transfer.Status = "Pending";
        transfer.Trans_Details = details;
        _dbContext.Stock_Trans.Add(transfer);
        _dbContext.SaveChanges();
        transaction.Commit();
    }

    public List<Stock_Tran> GetAllStockTransfers(int? sourcePurchaseId = null, int? destinationBranchId = null)
    {
        var transfers = _dbContext.Stock_Trans
            .Include(transfer => transfer.From_B)
                .ThenInclude(purchase => purchase.S_IdNavigation)
            .Include(transfer => transfer.To_B)
            .AsQueryable();
        if (sourcePurchaseId.HasValue)
        {
            transfers = transfers.Where(transfer => transfer.From_B_Id == sourcePurchaseId.Value);
        }
        if (destinationBranchId.HasValue)
        {
            transfers = transfers.Where(transfer => transfer.To_B_Id == destinationBranchId.Value);
        }
        return transfers.OrderByDescending(transfer => transfer.Trans_Date).ToList();
    }

    public Stock_Tran GetStockTransferById(int transferId)
    {
        return _dbContext.Stock_Trans
            .Include(transfer => transfer.From_B)
                .ThenInclude(purchase => purchase.S_IdNavigation)
            .Include(transfer => transfer.To_B)
            .Include(transfer => transfer.Trans_Details)
                .ThenInclude(detail => detail.P_IdNavigation)
            .FirstOrDefault(transfer => transfer.Trans_Id == transferId);
    }

    public void AddTransferItem(int transferId, int productId, decimal quantity)
    {
        if (quantity <= 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        }

        using var transaction = _dbContext.Database.BeginTransaction(IsolationLevel.Serializable);
        var transfer = _dbContext.Stock_Trans
            .Include(item => item.From_B)
            .SingleOrDefault(item => item.Trans_Id == transferId)
            ?? throw new InvalidOperationException("Stock transfer not found.");
        if (!string.Equals(transfer.Status, "Pending", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Items can only be added to a pending transfer.");
        }
        if (!string.Equals(transfer.From_B.Status, "Completed", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("The source purchase must remain completed while preparing a transfer.");
        }

        var purchaseDetail = _dbContext.Purchase_Details
            .FirstOrDefault(item => item.Purchase_P_Id == transfer.From_B_Id && item.Product_P_Id == productId)
            ?? throw new InvalidOperationException("Product is not included in the source purchase.");
        var sourceBranchId = transfer.From_B.B_Id
            ?? throw new InvalidOperationException("Source purchase has no branch assigned.");
        var inventory = _dbContext.Inventories
            .SingleOrDefault(item => item.B_Id == sourceBranchId && item.P_Id == productId);
        var alreadyTransferred = _dbContext.Trans_Details
            .Where(item => item.Trans_Id == transferId && item.P_Id == productId)
            .Sum(item => (decimal?)item.Quantity) ?? 0m;
        if (inventory == null || inventory.Quantity < alreadyTransferred + quantity)
        {
            throw new InvalidOperationException($"Insufficient source-branch stock for product #{productId}.");
        }

        _dbContext.Trans_Details.Add(new Trans_Detail
        {
            Quantity = quantity,
            Unit_Cost = purchaseDetail.Cost_Price,
            Trans_Id = transferId,
            P_Id = productId
        });
        _dbContext.SaveChanges();
        transaction.Commit();
    }

    public List<Stock_Tran> GetStockTransfersBySourceBranchId(int sourceBranchId)
    {
        return _dbContext.Stock_Trans
            .Where(transfer => transfer.From_B_Id == sourceBranchId)
            .Include(transfer => transfer.From_B)
                .ThenInclude(purchase => purchase.S_IdNavigation)
            .Include(transfer => transfer.To_B)
            .ToList();
    }

    public List<Stock_Tran> GetStockTransfersByDestinationBranchId(int destinationBranchId)
    {
        return _dbContext.Stock_Trans
            .Where(transfer => transfer.To_B_Id == destinationBranchId)
            .Include(transfer => transfer.From_B)
                .ThenInclude(purchase => purchase.S_IdNavigation)
            .Include(transfer => transfer.To_B)
            .ToList();
    }

    public void CancelStockTransfer(int transferId)
    {
        var transfer = _dbContext.Stock_Trans.Find(transferId);
        if (transfer == null)
        {
            throw new InvalidOperationException("Stock transfer not found.");
        }

        if (!string.Equals(transfer.Status, "Pending", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Only a pending stock transfer can be cancelled.");
        }

        transfer.Status = "Cancelled";
        _dbContext.SaveChanges();
    }

    public void ApproveStockTransfer(int transferId)
    {
        using var transaction = _dbContext.Database.BeginTransaction(IsolationLevel.Serializable);
        var transfer = _dbContext.Stock_Trans
            .Include(item => item.From_B)
            .Include(item => item.Trans_Details)
            .SingleOrDefault(item => item.Trans_Id == transferId)
            ?? throw new InvalidOperationException("Stock transfer not found.");

        if (!string.Equals(transfer.Status, "Pending", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Only a pending stock transfer can be approved.");
        }
        if (!string.Equals(transfer.From_B.Status, "Completed", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("The source purchase is no longer completed.");
        }

        if (transfer.Trans_Details.Count == 0)
        {
            throw new InvalidOperationException("A stock transfer must contain at least one item.");
        }

        var sourceBranchId = transfer.From_B.B_Id
            ?? throw new InvalidOperationException("Source purchase has no branch assigned.");
        if (sourceBranchId == transfer.To_B_Id)
        {
            throw new InvalidOperationException("Source and destination branches must be different.");
        }

        var sourceBranch = _dbContext.Branches.Find(sourceBranchId)
            ?? throw new InvalidOperationException("Source branch not found.");
        if (!_dbContext.Branches.Any(branch => branch.B_Id == transfer.To_B_Id))
        {
            throw new InvalidOperationException("Destination branch not found.");
        }

        var items = transfer.Trans_Details
            .GroupBy(item => item.P_Id)
            .Select(group => new { ProductId = group.Key, Quantity = group.Sum(item => item.Quantity) })
            .ToList();
        var sourceInventoryByProduct = new Dictionary<int, Inventory>();
        var destinationInventoryByProduct = new Dictionary<int, Inventory?>();

        foreach (var item in items)
        {
            var sourceInventory = _dbContext.Inventories
                .SingleOrDefault(record => record.B_Id == sourceBranchId && record.P_Id == item.ProductId);
            if (sourceInventory == null || sourceInventory.Quantity < item.Quantity)
            {
                throw new InvalidOperationException($"Insufficient source-branch stock for product #{item.ProductId}.");
            }

            sourceInventoryByProduct.Add(item.ProductId, sourceInventory);
            destinationInventoryByProduct.Add(
                item.ProductId,
                _dbContext.Inventories.SingleOrDefault(record =>
                    record.B_Id == transfer.To_B_Id && record.P_Id == item.ProductId));
        }

        var lastUpdate = int.Parse(DateTime.Today.ToString("yyyyMMdd", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
        var createdAt = DateTime.Now.ToString("O", CultureInfo.InvariantCulture);
        foreach (var item in items)
        {
            var sourceInventory = sourceInventoryByProduct[item.ProductId];
            sourceInventory.Quantity -= item.Quantity;
            sourceInventory.Last_Update = lastUpdate;

            var destinationInventory = destinationInventoryByProduct[item.ProductId];
            if (destinationInventory == null)
            {
                destinationInventory = new Inventory
                {
                    Quantity = 0m,
                    Last_Update = lastUpdate,
                    B_Id = transfer.To_B_Id,
                    P_Id = item.ProductId
                };
                _dbContext.Inventories.Add(destinationInventory);
            }

            destinationInventory.Quantity += item.Quantity;
            destinationInventory.Last_Update = lastUpdate;

            _dbContext.Inv_Trans.Add(new Inv_Tran
            {
                Trans_Type = "TransferOut",
                Quantity = item.Quantity,
                Current_Balance = sourceInventory.Quantity,
                Reference_Id = transfer.Trans_Id,
                Created_At = createdAt,
                B_Id = sourceBranchId,
                P_Id = item.ProductId,
                User_Id = sourceBranch.Manager_Id
            });
            _dbContext.Inv_Trans.Add(new Inv_Tran
            {
                Trans_Type = "TransferIn",
                Quantity = item.Quantity,
                Current_Balance = destinationInventory.Quantity,
                Reference_Id = transfer.Trans_Id,
                Created_At = createdAt,
                B_Id = transfer.To_B_Id,
                P_Id = item.ProductId,
                User_Id = sourceBranch.Manager_Id
            });
        }

        transfer.Status = "Approved";
        _dbContext.SaveChanges();
        transaction.Commit();
    }

}
