using project.Data;
using project.Models;
using project.Services.Interface;
using System.Data.Entity;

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

    public void AddPurchaseItem(Purchase_Detail detail)
    {
        if (detail.Quantity <= 0m)
        {
            throw new ArgumentException("Quantity must be greater than zero.");
        }

        var purchase = db.Purchases.Find(detail.Purchase_P_Id);
        if (purchase == null)
        {
            throw new Exception("Purchase not found.");
        }

    

        var product = db.Products.Find(detail.Product_P_Id);
        if (product == null)
        {
            throw new Exception("Product not found.");
        }

        var existingDetail = db.Purchase_Details
            .FirstOrDefault(d => d.Purchase_P_Id == purchase.P_Id && d.Product_P_Id == detail.Product_P_Id);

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
            detail.Line_Total = checked((int)Math.Round((detail.Quantity * detail.Cost_Price) - detail.Discount + detail.Tax_Amount, MidpointRounding.AwayFromZero));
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

        if (purchase.Status == "Completed")
        {
            throw new Exception("Cannot remove item after completing purchase.");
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

        foreach (var item in items)
        {
            var inventory = db.Inventories
                .FirstOrDefault(i => i.P_Id == item.Product_P_Id && i.B_Id == purchase.B_Id);

            if (inventory == null)
            {
                inventory = new Inventory
                {
                    P_Id = item.Product_P_Id,
                    B_Id = purchase.B_Id ?? throw new InvalidOperationException("Purchase must belong to a branch."),
                    Last_Update = int.Parse(DateTime.Today.ToString("yyyyMMdd")),
                    Quantity = 0m
                };
                db.Inventories.Add(inventory);
            }

            inventory.Quantity += item.Quantity;

            var product = db.Products.Find(item.Product_P_Id);
            if (product != null)
            {
                product.Cost_Price = item.Cost_Price;
            }

            db.Inv_Trans.Add(new Inv_Tran
            {
                P_Id = item.Product_P_Id,

                Quantity = item.Quantity,
                Trans_Type = "Purchase",
                Reference_Id = purchase.P_Id,
                
            });
        }

        purchase.Total_Amount = checked((int)Math.Round(items.Sum(d => d.Quantity * d.Cost_Price), MidpointRounding.AwayFromZero));
        purchase.Status = "Completed";
        db.SaveChanges();
    }

    public void CancelPurchase(int purchaseId)
    {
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
            var items = db.Purchase_Details
                .Where(d => d.Purchase_P_Id == purchaseId)
                .ToList();

            foreach (var item in items)
            {
                var inventory = db.Inventories
                    .FirstOrDefault(i => i.P_Id == item.Product_P_Id && i.B_Id == purchase.B_Id);

                if (inventory == null || inventory.Quantity < item.Quantity)
                {
                    throw new Exception("Insufficient inventory quantity to cancel completed purchase.");
                }

                inventory.Quantity -= item.Quantity;

                db.Inv_Trans.Add(new Inv_Tran
                {
                    P_Id = item.Product_P_Id,
                    Quantity = item.Quantity,
                    Trans_Type = "CancelPurchase",
                    Reference_Id = purchase.P_Id,
                   
                   
                });
            }
        }

        purchase.Status = "Cancelled";
        db.SaveChanges();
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