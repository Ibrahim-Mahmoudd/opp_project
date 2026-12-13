using project.Data;
using project.Models;
using project.Services.Interface;
using Microsoft.EntityFrameworkCore;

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
        var supplier = db.Suppliers.Find(purchase.S_Id);
        if (supplier == null)
        {
            throw new Exception("Supplier not found.");
        }

    

        db.Purchases.Add(purchase);
        db.SaveChanges();
        return purchase;
    }

    public void AddPurchaseItem( Purchase_Detail detail)
    {
        var purchase = db.Purchases.Find(detail.Purchase_P_Id);
        if (purchase == null)
        {
            throw new Exception("Purchase not found.");
        }
        if (purchase.Status != "Pending") throw new Exception("Items can only be changed while purchase is pending.");

        var product = db.Products.Find(detail.Product_P_Id);
        if (product == null)
        {
            throw new Exception("Product not found.");
        }

        var existingDetail = db.Purchase_Details
            .FirstOrDefault(d => d.Purchase_P_Id == purchase.P_Id && d.Product_P_Id == detail.Product_P_Id);

        if (existingDetail != null)
        {
            existingDetail.Quantity = (int.Parse(existingDetail.Quantity) + int.Parse(detail.Quantity)).ToString();
            existingDetail.Cost_Price = detail.Cost_Price;
            existingDetail.Discount = detail.Discount;
            existingDetail.Tax_Amount = detail.Tax_Amount;
            existingDetail.Line_Total = (int.Parse(existingDetail.Quantity) * existingDetail.Cost_Price) - existingDetail.Discount + existingDetail.Tax_Amount;
        }
        else
        {
            detail.Purchase_P_Id =purchase.P_Id;
            detail.Line_Total = (int.Parse(detail.Quantity) * detail.Cost_Price) - detail.Discount + detail.Tax_Amount;
            db.Purchase_Details.Add(detail);
        }

        db.SaveChanges();
        CalculateTotal(purchase.P_Id);
    }

    public void RemovePurchaseItem(int purchaseId, int detailId)
    {
        var purchase = db.Purchases.Find(purchaseId);
        if (purchase == null)
        {
            throw new Exception("Purchase not found.");
        }

        if (purchase.Status != "Pending")
        {
            throw new Exception("Items can only be removed while purchase is pending.");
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
            .ToList()
            .Sum(d => d.Line_Total);

        purchase.Total_Amount = total;
        db.SaveChanges();
        return total;
    }

    public void CompletePurchase(int purchaseId, int branchId, int userId)
    {
        using var dbTransaction = db.Database.BeginTransaction();
        var purchase = db.Purchases.Find(purchaseId) ?? throw new Exception("Purchase not found.");
        if (purchase.Status == "Completed") throw new Exception("Purchase is already completed.");
        if (purchase.Status == "Cancelled") throw new Exception("Cannot complete a cancelled purchase.");
        if (!db.Branches.Any(b => b.B_Id == branchId)) throw new Exception("Branch not found.");
        if (!db.Users.Any(u => u.User_Id == userId)) throw new Exception("User not found.");

        var items = db.Purchase_Details.Where(d => d.Purchase_P_Id == purchaseId).ToList();
        if (items.Count == 0) throw new Exception("Purchase has no items.");

        var nextInventoryId = db.Inventories.Select(i => (int?)i.Inv_Id).Max() ?? 0;
        var nextTransactionId = db.Inv_Trans.Select(t => (int?)t.T_Id).Max() ?? 0;

        foreach (var item in items)
        {
            var quantity = int.Parse(item.Quantity);
            if (quantity <= 0) throw new Exception("Item quantity must be greater than zero.");
            var inventory = db.Inventories.FirstOrDefault(i => i.P_Id == item.Product_P_Id && i.B_Id == branchId);
            if (inventory == null)
            {
                inventory = new Inventory
                {
                    Inv_Id = ++nextInventoryId, P_Id = item.Product_P_Id, B_Id = branchId,
                    Quantity = "0", Last_Update = DateOnly.FromDateTime(DateTime.UtcNow).DayNumber
                };
                db.Inventories.Add(inventory);
            }
            var newBalance = int.Parse(inventory.Quantity) + quantity;
            inventory.Quantity = newBalance.ToString();
            inventory.Last_Update = DateOnly.FromDateTime(DateTime.UtcNow).DayNumber;

            var product = db.Products.Find(item.Product_P_Id);
            if (product != null) product.Cost_Price = item.Cost_Price;

            db.Inv_Trans.Add(new Inv_Tran
            {
                T_Id = ++nextTransactionId, P_Id = item.Product_P_Id, B_Id = branchId,
                User_Id = userId, Quantity = quantity.ToString(), Current_Balance = newBalance.ToString(),
                Trans_Type = "Purchase", Reference_Id = purchaseId, Created_At = DateTime.UtcNow.ToString("O")
            });
        }

        purchase.Total_Amount = items.Sum(d => d.Line_Total);
        purchase.Status = "Completed";
        db.SaveChanges();
        dbTransaction.Commit();
    }

    public void CancelPurchase(int purchaseId)
    {
        using var dbTransaction = db.Database.BeginTransaction();
        var purchase = db.Purchases.Find(purchaseId) ?? throw new Exception("Purchase not found.");
        if (purchase.Status == "Cancelled") throw new Exception("Purchase is already cancelled.");

        if (purchase.Status == "Completed")
        {
            var originalTransactions = db.Inv_Trans
                .Where(t => t.Reference_Id == purchaseId && t.Trans_Type == "Purchase")
                .ToList();
            if (originalTransactions.Count == 0)
                throw new Exception("Cannot reverse this purchase because its inventory transaction history is missing.");

            var nextTransactionId = db.Inv_Trans.Select(t => (int?)t.T_Id).Max() ?? 0;
            foreach (var original in originalTransactions)
            {
                var inventory = db.Inventories.FirstOrDefault(i => i.P_Id == original.P_Id && i.B_Id == original.B_Id)
                    ?? throw new Exception("Inventory record not found while reversing purchase.");
                var quantity = int.Parse(original.Quantity);
                var current = int.Parse(inventory.Quantity);
                if (current < quantity) throw new Exception("Insufficient stock to cancel this completed purchase.");
                var balance = current - quantity;
                inventory.Quantity = balance.ToString();
                inventory.Last_Update = DateOnly.FromDateTime(DateTime.UtcNow).DayNumber;
                db.Inv_Trans.Add(new Inv_Tran
                {
                    T_Id = ++nextTransactionId, P_Id = original.P_Id, B_Id = original.B_Id,
                    User_Id = original.User_Id, Quantity = quantity.ToString(), Current_Balance = balance.ToString(),
                    Trans_Type = "CancelPurchase", Reference_Id = purchaseId, Created_At = DateTime.UtcNow.ToString("O")
                });
            }
        }

        purchase.Status = "Cancelled";
        db.SaveChanges();
        dbTransaction.Commit();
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
        return db.Purchases.ToList();
    }

    public List<Purchase> GetPurchasesBySupplier(int supplierId)
    {
        return db.Purchases
            .Include(p=>p.Purchase_Details)
            .Where(p => p.S_Id == supplierId)
            .ToList();
    }

    public List<Purchase> GetPurchasesByBranch(int branchId)
    {
        if (!db.Branches.Any(b => b.B_Id == branchId))
        {
            throw new Exception("Branch not found.");
        }
        if(!db.Stock_Trans.Any(s => s.To_B_Id == branchId))
        {
            throw new Exception("No stock transactions found for the specified branch.");
        }
        return db.Purchases
            .Include(p=>p.Purchase_Details)
            .Where(p => p.Stock_Trans.Any(s => s.To_B_Id == branchId))
            .ToList();
    }   
}