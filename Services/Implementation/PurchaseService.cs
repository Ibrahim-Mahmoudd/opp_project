using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using project.Services.Interface;

namespace project.Services.Implementation;

public class PurchaseServices : IPurchaseServices
{
    private readonly PosDbContext _db;
    public PurchaseServices(PosDbContext db) => _db = db;

    public Purchase CreatePurchase(Purchase purchase)
    {
        var details = purchase.Purchase_Details?.Select(d => new
        {
            Product_P_Id = d.Product_P_Id,
            Quantity = d.Quantity,
            Cost_Price = d.Cost_Price,
            Discount = d.Discount,
            Tax_Amount = d.Tax_Amount
        }).ToList() ?? new();

        var json = JsonSerializer.Serialize(details);
        var id = _db.Database.SqlQuery<int>($@"
            EXEC dbo.usp_Purchase_Create
                @PurchaseDate={purchase.P_Date},
                @SupplierId={purchase.S_Id},
                @BranchId={purchase.B_Id},
                @DetailsJson={json}").Single();

        return GetPurchaseById(id);
    }

    public void AddPurchaseItem(Purchase_Detail detail) =>
        _db.Database.ExecuteSqlInterpolated($@"
            EXEC dbo.usp_Purchase_AddItem
                @PurchaseId={detail.Purchase_P_Id},
                @ProductId={detail.Product_P_Id},
                @Quantity={detail.Quantity},
                @CostPrice={detail.Cost_Price},
                @Discount={detail.Discount},
                @TaxAmount={detail.Tax_Amount}");

    public void RemovePurchaseItem(int purchaseItemId, int detailId) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Purchase_RemoveItem @PurchaseId={purchaseItemId}, @DetailId={detailId}");

    public decimal CalculateTotal(int purchaseId) =>
        _db.Database.SqlQuery<decimal>($"EXEC dbo.usp_Purchase_CalculateTotal @PurchaseId={purchaseId}").Single();

    public void CompletePurchase(int purchaseId) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Purchase_Complete @PurchaseId={purchaseId}");

    public void CancelPurchase(int purchaseId) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Purchase_Cancel @PurchaseId={purchaseId}");

    public Purchase GetPurchaseById(int id)
    {
        var purchase = _db.Purchases
            .FromSqlInterpolated($"EXEC dbo.usp_Purchase_Get @Id={id}, @SupplierId={null}, @BranchId={null}")
            .AsNoTracking().SingleOrDefault()
            ?? throw new InvalidOperationException("Purchase not found.");
        HydratePurchases(new List<Purchase> { purchase });
        return purchase;
    }

    public List<Purchase> GetAllPurchases()
    {
        var rows = _db.Purchases
            .FromSqlInterpolated($"EXEC dbo.usp_Purchase_Get @Id={null}, @SupplierId={null}, @BranchId={null}")
            .AsNoTracking().ToList();
        return HydratePurchases(rows);
    }

    public List<Purchase> GetPurchasesBySupplier(int supplierId)
    {
        var rows = _db.Purchases
            .FromSqlInterpolated($"EXEC dbo.usp_Purchase_Get @Id={null}, @SupplierId={supplierId}, @BranchId={null}")
            .AsNoTracking().ToList();
        return HydratePurchases(rows);
    }

    public List<Purchase> GetPurchasesByBranch(int branchId)
    {
        if (!_db.Branches.Any(b => b.B_Id == branchId))
            throw new InvalidOperationException("Branch not found.");

        var rows = _db.Purchases
            .FromSqlInterpolated($"EXEC dbo.usp_Purchase_Get @Id={null}, @SupplierId={null}, @BranchId={branchId}")
            .AsNoTracking().ToList();
        return HydratePurchases(rows);
    }

    private List<Purchase> HydratePurchases(List<Purchase> purchases)
    {
        if (purchases.Count == 0) return purchases;

        var purchaseIds = purchases.Select(x => x.P_Id).ToArray();
        var supplierIds = purchases.Select(x => x.S_Id).Distinct().ToArray();
        var branchIds = purchases.Where(x => x.B_Id.HasValue).Select(x => x.B_Id!.Value).Distinct().ToArray();

        var suppliers = _db.Suppliers.AsNoTracking().Where(x => supplierIds.Contains(x.S_Id))
            .ToDictionary(x => x.S_Id);
        var branches = _db.Branches.AsNoTracking().Where(x => branchIds.Contains(x.B_Id))
            .ToDictionary(x => x.B_Id);
        var details = _db.Purchase_Details.AsNoTracking()
            .Where(x => purchaseIds.Contains(x.Purchase_P_Id))
            .Include(x => x.Product_P)
            .ToList()
            .GroupBy(x => x.Purchase_P_Id)
            .ToDictionary(g => g.Key, g => g.ToList());

        foreach (var purchase in purchases)
        {
            purchase.S_IdNavigation = suppliers[purchase.S_Id];
            purchase.B_IdNavigation = purchase.B_Id.HasValue ? branches.GetValueOrDefault(purchase.B_Id.Value) : null;
            purchase.Purchase_Details = details.GetValueOrDefault(purchase.P_Id) ?? new List<Purchase_Detail>();
            foreach (var detail in purchase.Purchase_Details)
                detail.Product_PNavigation = purchase;
        }
        return purchases;
    }
}
