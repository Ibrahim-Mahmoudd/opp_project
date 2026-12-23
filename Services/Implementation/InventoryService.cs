using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using project.Services.Interface;

namespace project.Services.Implementation;

public class InventoryService : IInventoryService
{
    private readonly PosDbContext _db;

    public InventoryService(PosDbContext db) => _db = db;

    public List<Inventory> GetAllInventoryItems(int? productId = null, int? branchId = null)
    {
        var rows = _db.Inventories
            .FromSqlInterpolated($"EXEC dbo.usp_Inventory_GetAll @ProductId={productId}, @BranchId={branchId}")
            .AsNoTracking()
            .ToList();

        return LoadNavigations(rows);
    }

    public List<Inventory> GetInventoryByBranch(int branchId)
    {
        var rows = _db.Inventories
            .FromSqlInterpolated($"EXEC dbo.usp_Inventory_GetByBranch @BranchId={branchId}")
            .AsNoTracking()
            .ToList();

        return LoadNavigations(rows);
    }

    public List<Inventory> GetProductStock(int productId) => GetInventoryByProduct(productId);

    public List<Inventory> GetLowStockProducts()
    {
        const decimal threshold = 10m;
        var rows = _db.Inventories
            .FromSqlInterpolated($"EXEC dbo.usp_Inventory_GetLowStock @Threshold={threshold}")
            .AsNoTracking()
            .ToList();

        return LoadNavigations(rows);
    }

    public List<Inventory> CheckAvailability(int productId, int branchId)
    {
        var rows = _db.Inventories
            .FromSqlInterpolated($"EXEC dbo.usp_Inventory_CheckAvailability @ProductId={productId}, @BranchId={branchId}")
            .AsNoTracking()
            .ToList();

        return LoadNavigations(rows);
    }

    public List<Inventory> GetInventoryByProduct(int productId)
    {
        var rows = _db.Inventories
            .FromSqlInterpolated($"EXEC dbo.usp_Inventory_GetByProduct @ProductId={productId}")
            .AsNoTracking()
            .ToList();

        return LoadNavigations(rows);
    }

    // Keep the existing navigation-property contract with two batched lookup queries.
    private List<Inventory> LoadNavigations(List<Inventory> rows)
    {
        if (rows.Count == 0)
            return rows;

        var productIds = rows.Select(x => x.P_Id).Distinct().ToArray();
        var branchIds = rows.Select(x => x.B_Id).Distinct().ToArray();

        var products = _db.Products.AsNoTracking()
            .Where(x => productIds.Contains(x.P_Id))
            .ToDictionary(x => x.P_Id);

        var branches = _db.Branches.AsNoTracking()
            .Where(x => branchIds.Contains(x.B_Id))
            .ToDictionary(x => x.B_Id);

        foreach (var row in rows)
        {
            row.P_IdNavigation = products[row.P_Id];
            row.B_IdNavigation = branches[row.B_Id];
        }

        return rows;
    }
}
