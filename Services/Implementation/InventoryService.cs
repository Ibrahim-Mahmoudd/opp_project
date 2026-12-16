using project.Models;
using project.Services.Interface;
using Microsoft.EntityFrameworkCore.SqlServer;
using project.Data;
using Microsoft.EntityFrameworkCore ;

namespace project.Services.Implementation;

public class InventoryService : IInventoryService
{
    private readonly PosDbContext db;
    public InventoryService(PosDbContext db)
    {
        this.db = db;
    }
    public List<Inventory> GetAllInventoryItems(int? productId = null, int? branchId = null)
    {
        var inventoryItems = db.Inventories
            .Include(inventory => inventory.P_IdNavigation)
            .Include(inventory => inventory.B_IdNavigation)
            .AsQueryable();
        if (productId.HasValue)
        {
            inventoryItems = inventoryItems.Where(inventory => inventory.P_Id == productId.Value);
        }
        if (branchId.HasValue)
        {
            inventoryItems = inventoryItems.Where(inventory => inventory.B_Id == branchId.Value);
        }
        return inventoryItems.ToList();
    }
    public List<Inventory> GetInventoryByBranch(int branchId)
    {
        
        var inventoryByBranch = db.Inventories
            .Where(i => i.B_Id == branchId)
            .Include(i => i.B_IdNavigation)
            .Include(i => i.P_IdNavigation)
            .ToList();
        return inventoryByBranch;
        
    }
    public List<Inventory> GetProductStock(int productId)
    {
        var productStack = db.Inventories
            .Where(i => i.P_Id == productId)
            .Include(i => i.P_IdNavigation)
            .Include(i => i.B_IdNavigation)
            .ToList();
        return productStack;
        
    }
    public List<Inventory> GetLowStockProducts()
    {
        var lowStockProducts = db.Inventories
            .Where(i => i.Quantity < 10m)
            .Include(i => i.P_IdNavigation)
            .Include(i => i.B_IdNavigation)
            .ToList();
        return lowStockProducts;
        
    }
    public List<Inventory> CheckAvailability (int productId, int branchId)
    {
        var availability = db.Inventories
            .Where(i => i.P_Id == productId && i.B_Id == branchId)
            .Include(i => i.P_IdNavigation)
            .Include(i => i.B_IdNavigation)
            .ToList();
        return availability;
        
    }
    public List<Inventory> GetInventoryByProduct (int productId)
    {
        var inventoryByProduct = db.Inventories
            .Where(i => i.P_Id == productId)
            .Include(i => i.P_IdNavigation)
            .Include(i => i.B_IdNavigation)
            .ToList();
        return inventoryByProduct;
        
    }

}