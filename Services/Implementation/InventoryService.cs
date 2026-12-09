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
    public List<Inventory> GetAllInventoryItems()
    {
        return db.Inventories.ToList();
    }
    public List<Inventory> GetInventoryByBranch(int branchId)
    {
        
        var inventoryByBranch = db.Inventories
            .Where(i => i.B_Id == branchId)
            .Include(i => i.B_Id)
            .ToList();
        if (inventoryByBranch == null || !inventoryByBranch.Any())
        {
            throw new Exception("No inventory items found for the specified branch.");
        }
        else
        {
            return inventoryByBranch;
        }
        
    }
    public List<Inventory> GetProductStock(int productId)
    {
        var productStack = db.Inventories
            .Where(i => i.P_Id == productId)
            .Include(i => i.P_Id)
            .ToList();
        if (productStack == null || !productStack.Any())
        {
            throw new Exception("No inventory items found for the specified product.");
        }
        else
        {
            return productStack;
        }
        
    }
    public List<Inventory> GetLowStockProducts()
    {
        var lowStockProducts = db.Inventories
            .Where(i => int.Parse(i.Quantity) < 10) 
            .Include(i => i.P_Id)
            .ToList();  
        if (lowStockProducts == null || !lowStockProducts.Any())
        {
            throw new Exception("No low stock products found.");
        }
        else
        {
            return lowStockProducts;
        }
        
    }
    public List<Inventory> CheckAvailability (int productId, int branchId)
    {
        var availability = db.Inventories
            .Where(i => i.P_Id == productId && i.B_Id == branchId)
            .Include(i => i.P_Id)
            .Include(i => i.B_Id)
            .ToList();
        if (availability == null || !availability.Any())
        {
            throw new Exception("Product not available in the specified branch.");
        }
        else
        {
            return availability;
        }
        
    }
    public List<Inventory> GetInventoryByProduct (int productId)
    {
        var inventoryByProduct = db.Inventories
            .Where(i => i.P_Id == productId)
            .Include(i => i.P_Id)
            .ToList();
        if (inventoryByProduct == null || !inventoryByProduct.Any())
        {
            throw new Exception("No inventory items found for the specified product.");
        }
        else
        {
            return inventoryByProduct;
        }
        
    }

}