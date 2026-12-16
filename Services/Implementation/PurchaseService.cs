using project.Data;
using project.Models;
using project.Services.Interface;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Globalization;

namespace project.Services.Implementation;

public class PurchaseServices : IPurchaseServices
{
    private readonly PosDbContext db;

    public PurchaseServices(PosDbContext db)
    {
        this.db = db;
    }

    public Purchase CreatePurchase(Purchase purchase)
    {
        using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
        purchase.P_Id = 0;
        if (purchase.P_Date == default)
        {
            throw new InvalidOperationException("A valid purchase date is required.");
        }

        if (!db.Suppliers.Any(supplier => supplier.S_Id == purchase.S_Id))
        {
            throw new InvalidOperationException("Supplier not found.");
        }

        if (!purchase.B_Id.HasValue || !db.Branches.Any(branch => branch.B_Id == purchase.B_Id.Value))
        {
            throw new InvalidOperationException("Select an existing branch.");
        }

        var details = purchase.Purchase_Details?
            .Where(detail => detail.Product_P_Id > 0 && detail.Quantity > 0m)
            .ToList() ?? new List<Purchase_Detail>();
        purchase.Purchase_Details = details;
        if (details.Count == 0)
        {
            throw new InvalidOperationException("Add at least one product to the purchase.");
        }

        foreach (var detail in details)
        {
            detail.PD_Id = 0;
            detail.Purchase_P_Id = 0;
            detail.Product_PNavigation = purchase;
            if (detail.Quantity <= 0m || detail.Cost_Price < 0 || detail.Discount < 0 || detail.Tax_Amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(purchase.Purchase_Details), "Enter a positive quantity and non-negative price, discount, and tax.");
            }

            if (!db.Products.Any(product => product.P_Id == detail.Product_P_Id))
            {
                throw new InvalidOperationException($"Product #{detail.Product_P_Id} was not found.");
            }

            var lineTotal = detail.Quantity * detail.Cost_Price - detail.Discount + detail.Tax_Amount;
            if (lineTotal < 0m)
            {
                throw new ArgumentOutOfRangeException(nameof(detail.Discount), "Discount cannot exceed the item cost.");
            }

            detail.Line_Total = checked((int)Math.Round(lineTotal, MidpointRounding.AwayFromZero));
        }

        purchase.Status = "Open";
        purchase.Paid_Amount = 0;
        purchase.Total_Amount = details.Sum(detail => detail.Line_Total);
        db.Purchases.Add(purchase);
        db.SaveChanges();
        transaction.Commit();
        return purchase;
    }

    public void AddPurchaseItem(Purchase_Detail detail)
    {
        using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
        var purchase = db.Purchases.Find(detail.Purchase_P_Id);
        if (purchase == null)
        {
            throw new Exception("Purchase not found.");
        }

        if (!string.Equals(purchase.Status, "Open", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Items can only be added to an open purchase.");
        }

        if (detail.Quantity <= 0m)
        {
            throw new ArgumentException("Quantity must be greater than zero.");
        }
        if (detail.Cost_Price < 0 || detail.Discount < 0 || detail.Tax_Amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(detail), "Price, discount, and tax must be non-negative.");
        }

        var product = db.Products.Find(detail.Product_P_Id);
        if (product == null)
        {
            throw new Exception("Product not found.");
        }

        var existingDetail = db.Purchase_Details
            .FirstOrDefault(d => d.Purchase_P_Id == purchase.P_Id && d.Product_P_Id == detail.Product_P_Id);
        var lineTotal = detail.Quantity * detail.Cost_Price - detail.Discount + detail.Tax_Amount;
        if (lineTotal < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(detail.Discount), "Discount cannot exceed the item cost.");
        }

        if (existingDetail != null)
        {
            existingDetail.Quantity += detail.Quantity;
            existingDetail.Cost_Price = detail.Cost_Price;
            existingDetail.Discount = detail.Discount;
            existingDetail.Tax_Amount = detail.Tax_Amount;
            existingDetail.Line_Total = checked((int)Math.Round((existingDetail.Quantity * existingDetail.Cost_Price) - existingDetail.Discount + existingDetail.Tax_Amount, MidpointRounding.AwayFromZero));
        }
        else
        {
            detail.Purchase_P_Id = purchase.P_Id;
            detail.PD_Id = 0;
            detail.Line_Total = checked((int)Math.Round(lineTotal, MidpointRounding.AwayFromZero));
            db.Purchase_Details.Add(detail);
        }

        db.SaveChanges();
        CalculateTotal(purchase.P_Id);
        transaction.Commit();
    }

    public void RemovePurchaseItem(int purchaseId, int detailId)
    {
        var purchase = db.Purchases.Find(purchaseId);
        if (purchase == null)
        {
            throw new Exception("Purchase not found.");
        }

        if (!string.Equals(purchase.Status, "Open", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Items can only be removed from an open purchase.");
        }

        var detail = db.Purchase_Details
            .FirstOrDefault(d => d.PD_Id == detailId && d.Purchase_P_Id == purchaseId);

        if (detail == null)
        {
            throw new Exception("Purchase Item not found.");
        }
      
        db.Purchase_Details.Remove(detail);
        db.SaveChanges();
        CalculateTotal(purchase.P_Id);
    }

    public decimal CalculateTotal(int purchaseId)
    {
        var purchase = db.Purchases.Find(purchaseId);
        if (purchase == null)
        {
            throw new Exception("Purchase not found.");
        }

        var total = db.Purchase_Details
            .Where(d => d.Purchase_P_Id == purchaseId)
            .Sum(d => d.Line_Total);

        purchase.Total_Amount = total;
        db.SaveChanges();
        return total;
    }

    public void CompletePurchase(int purchaseId)
    {
        using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
        var purchase = db.Purchases.Find(purchaseId);
        if (purchase == null)
        {
            throw new Exception("Purchase not found.");
        }

        if (purchase.B_Id == null)
        {
            throw new InvalidOperationException("A branch must be selected before completing the purchase.");
        }

        if (purchase.Status == "Completed")
        {
            throw new Exception("Purchase is already completed.");
        }

        if (purchase.Status == "Cancelled")
        {
            throw new Exception("Cannot complete a cancelled purchase.");
        }

        var items = db.Purchase_Details
            .Where(d => d.Purchase_P_Id == purchaseId)
            .ToList();

        if (items.Count == 0)
        {
            throw new Exception("Purchase has no items.");
        }

        var branch = db.Branches.Find(purchase.B_Id.Value)
            ?? throw new InvalidOperationException("Purchase branch not found.");
        var createdAt = DateTime.Now.ToString("O", CultureInfo.InvariantCulture);
        var lastUpdate = int.Parse(DateTime.Today.ToString("yyyyMMdd", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);

        var itemsByProduct = items.GroupBy(item => item.Product_P_Id).ToList();
        foreach (var productItems in itemsByProduct)
        {
            var item = productItems.Last();
            var quantity = productItems.Sum(productItem => productItem.Quantity);
            var inventory = db.Inventories
                .FirstOrDefault(i => i.P_Id == item.Product_P_Id && i.B_Id == purchase.B_Id);

            if (inventory == null)
            {
                inventory = new Inventory
                {
                    P_Id = item.Product_P_Id,
                    B_Id = purchase.B_Id.Value,
                    Last_Update = lastUpdate,
                    Quantity = 0m
                };
                db.Inventories.Add(inventory);
            }

            inventory.Quantity += quantity;
            inventory.Last_Update = lastUpdate;

            var product = db.Products.Find(item.Product_P_Id);
            if (product != null)
            {
                product.Cost_Price = item.Cost_Price;
            }

            db.Inv_Trans.Add(new Inv_Tran
            {
                P_Id = item.Product_P_Id,
                Quantity = quantity,
                Trans_Type = "Purchase",
                Current_Balance = inventory.Quantity,
                Reference_Id = purchase.P_Id,
                Created_At = createdAt,
                B_Id = purchase.B_Id.Value,
                User_Id = branch.Manager_Id
            });
        }

        purchase.Total_Amount = items.Sum(item => item.Line_Total);
        purchase.Status = "Completed";
        db.SaveChanges();
        transaction.Commit();
    }

    public void CancelPurchase(int purchaseId)
    {
        using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
        var purchase = db.Purchases.Find(purchaseId);
        if (purchase == null)
        {
            throw new Exception("Purchase not found.");
        }

        if (purchase.Status == "Cancelled")
        {
            throw new Exception("Purchase is already cancelled.");
        }

        if (purchase.Status == "Completed")
        {
            if (!purchase.B_Id.HasValue)
            {
                throw new InvalidOperationException("Completed purchase has no branch assigned.");
            }

            var branch = db.Branches.Find(purchase.B_Id.Value)
                ?? throw new InvalidOperationException("Purchase branch not found.");
            var items = db.Purchase_Details
                .Where(d => d.Purchase_P_Id == purchaseId)
                .ToList();
            var quantitiesByProduct = items
                .GroupBy(item => item.Product_P_Id)
                .Select(group => new { ProductId = group.Key, Quantity = group.Sum(item => item.Quantity) })
                .ToList();

            var inventoryByProduct = new Dictionary<int, Inventory>();
            foreach (var item in quantitiesByProduct)
            {
                var inventory = db.Inventories
                    .FirstOrDefault(i => i.P_Id == item.ProductId && i.B_Id == purchase.B_Id);

                if (inventory == null || inventory.Quantity < item.Quantity)
                {
                    throw new InvalidOperationException($"Insufficient inventory quantity to cancel product #{item.ProductId}.");
                }

                inventoryByProduct[item.ProductId] = inventory;
            }

            var createdAt = DateTime.Now.ToString("O", CultureInfo.InvariantCulture);
            var lastUpdate = int.Parse(DateTime.Today.ToString("yyyyMMdd", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
            foreach (var item in quantitiesByProduct)
            {
                var inventory = inventoryByProduct[item.ProductId];
                inventory.Quantity -= item.Quantity;
                inventory.Last_Update = lastUpdate;
                db.Inv_Trans.Add(new Inv_Tran
                {
                    P_Id = item.ProductId,
                    Quantity = item.Quantity,
                    Trans_Type = "CancelPurchase",
                    Reference_Id = purchase.P_Id,
                    Current_Balance = inventory.Quantity,
                    Created_At = createdAt,
                    B_Id = purchase.B_Id.Value,
                    User_Id = branch.Manager_Id
                });
            }
        }

        purchase.Status = "Cancelled";
        db.SaveChanges();
        transaction.Commit();
    }

    public Purchase GetPurchaseById(int id)
    {
        var purchase = db.Purchases.Find(id);
        if (purchase == null)
        {
            throw new Exception("Purchase not found.");
        }

        return purchase;
    }

    public List<Purchase> GetAllPurchases()
    {
        return db.Purchases
            .Include(purchase => purchase.S_IdNavigation)
            .Include(purchase => purchase.B_IdNavigation)
            .OrderByDescending(purchase => purchase.P_Date)
            .ToList();
    }

    public List<Purchase> GetPurchasesBySupplier(int supplierId)
    {
        return db.Purchases
            .Include(purchase => purchase.Purchase_Details)
            .Include(purchase => purchase.S_IdNavigation)
            .Include(purchase => purchase.B_IdNavigation)
            .Where(p => p.S_Id == supplierId)
            .ToList();
    }

    public List<Purchase> GetPurchasesByBranch(int branchId)
    {
        if (!db.Branches.Any(b => b.B_Id == branchId))
        {
            throw new Exception("Branch not found.");
        }
        return db.Purchases
            .Include(purchase => purchase.Purchase_Details)
            .Include(purchase => purchase.S_IdNavigation)
            .Include(purchase => purchase.B_IdNavigation)
            .Where(purchase => purchase.B_Id == branchId)
            .ToList();
    }   
}