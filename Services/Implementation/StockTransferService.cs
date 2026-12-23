using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using project.Services.Interface;

namespace project.Services.Implementation;

public class StockTransferService : IStockTransferService
{
    private readonly PosDbContext _db;
    public StockTransferService(PosDbContext db) => _db = db;

    public void CreateStockTransfer(Stock_Tran transfer)
    {
        var details = transfer.Trans_Details?.Select(d => new { P_Id = d.P_Id, Quantity = d.Quantity }).ToList() ?? new();
        var json = JsonSerializer.Serialize(details);
        _db.Database.SqlQuery<int>($@"
            EXEC dbo.usp_StockTransfer_Create
                @TransferDate={transfer.Trans_Date},
                @SourcePurchaseId={transfer.From_B_Id},
                @DestinationBranchId={transfer.To_B_Id},
                @DetailsJson={json}").Single();
    }

    public List<Stock_Tran> GetAllStockTransfers(int? sourcePurchaseId = null, int? destinationBranchId = null)
    {
        var rows = _db.Stock_Trans
            .FromSqlInterpolated($"EXEC dbo.usp_StockTransfer_Get @Id={null}, @SourceBranchId={null}, @DestinationBranchId={destinationBranchId}")
            .AsNoTracking().ToList();

        if (sourcePurchaseId.HasValue)
            rows = rows.Where(x => x.From_B_Id == sourcePurchaseId.Value).ToList();

        return HydrateTransfers(rows);
    }

    public Stock_Tran GetStockTransferById(int transferId)
    {
        var transfer = _db.Stock_Trans
            .FromSqlInterpolated($"EXEC dbo.usp_StockTransfer_Get @Id={transferId}, @SourceBranchId={null}, @DestinationBranchId={null}")
            .AsNoTracking().SingleOrDefault()
            ?? throw new InvalidOperationException("Stock transfer not found.");
        HydrateTransfers(new List<Stock_Tran> { transfer });
        return transfer;
    }

    public List<Stock_Tran> GetStockTransfersBySourceBranchId(int sourceBranchId)
    {
        var rows = _db.Stock_Trans
            .FromSqlInterpolated($"EXEC dbo.usp_StockTransfer_Get @Id={null}, @SourceBranchId={sourceBranchId}, @DestinationBranchId={null}")
            .AsNoTracking().ToList();
        return HydrateTransfers(rows);
    }

    public List<Stock_Tran> GetStockTransfersByDestinationBranchId(int destinationBranchId)
    {
        var rows = _db.Stock_Trans
            .FromSqlInterpolated($"EXEC dbo.usp_StockTransfer_Get @Id={null}, @SourceBranchId={null}, @DestinationBranchId={destinationBranchId}")
            .AsNoTracking().ToList();
        return HydrateTransfers(rows);
    }

    public void AddTransferItem(int transferId, int productId, decimal quantity) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_StockTransfer_AddItem @TransferId={transferId}, @ProductId={productId}, @Quantity={quantity}");

    public void CancelStockTransfer(int transferId) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_StockTransfer_Cancel @TransferId={transferId}");

    public void ApproveStockTransfer(int transferId) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_StockTransfer_Approve @TransferId={transferId}");

    private List<Stock_Tran> HydrateTransfers(List<Stock_Tran> transfers)
    {
        if (transfers.Count == 0) return transfers;

        var purchaseIds = transfers.Select(x => x.From_B_Id).Distinct().ToArray();
        var branchIds = transfers.Select(x => x.To_B_Id).Distinct().ToArray();
        var transferIds = transfers.Select(x => x.Trans_Id).ToArray();

        var purchases = _db.Purchases.AsNoTracking()
            .Where(x => purchaseIds.Contains(x.P_Id)).ToList();
        var supplierIds = purchases.Select(x => x.S_Id).Distinct().ToArray();
        var sourceBranchIds = purchases.Where(x => x.B_Id.HasValue).Select(x => x.B_Id!.Value).Distinct().ToArray();
        var suppliers = _db.Suppliers.AsNoTracking().Where(x => supplierIds.Contains(x.S_Id)).ToDictionary(x => x.S_Id);
        var sourceBranches = _db.Branches.AsNoTracking().Where(x => sourceBranchIds.Contains(x.B_Id)).ToDictionary(x => x.B_Id);
        var destinationBranches = _db.Branches.AsNoTracking().Where(x => branchIds.Contains(x.B_Id)).ToDictionary(x => x.B_Id);
        var purchaseById = purchases.ToDictionary(x => x.P_Id);
        foreach (var purchase in purchases)
        {
            purchase.S_IdNavigation = suppliers[purchase.S_Id];
            purchase.B_IdNavigation = purchase.B_Id.HasValue ? sourceBranches.GetValueOrDefault(purchase.B_Id.Value) : null;
        }

        var details = _db.Trans_Details.AsNoTracking()
            .Where(x => transferIds.Contains(x.Trans_Id))
            .Include(x => x.P_IdNavigation)
            .ToList()
            .GroupBy(x => x.Trans_Id)
            .ToDictionary(g => g.Key, g => g.ToList());

        foreach (var transfer in transfers)
        {
            transfer.From_B = purchaseById[transfer.From_B_Id];
            transfer.To_B = destinationBranches[transfer.To_B_Id];
            transfer.Trans_Details = details.GetValueOrDefault(transfer.Trans_Id) ?? new List<Trans_Detail>();
            foreach (var detail in transfer.Trans_Details)
                detail.Trans = transfer;
        }
        return transfers;
    }
}
