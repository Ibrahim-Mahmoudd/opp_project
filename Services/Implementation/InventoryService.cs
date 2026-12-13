using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using project.Services.Interface;

namespace project.Services.Implementation;

public class InventoryService : IInventoryService
{
    private readonly PosDbContext db;
    public InventoryService(PosDbContext db) => this.db = db;

    public List<Inventory> GetAllInventoryItems() =>
        db.Inventories.AsNoTracking()
            .Include(i => i.P_IdNavigation)
            .Include(i => i.B_IdNavigation)
            .ToList();

    public List<Inventory> GetInventoryByBranch(int branchId) =>
        db.Inventories.AsNoTracking()
            .Include(i => i.P_IdNavigation)
            .Include(i => i.B_IdNavigation)
            .Where(i => i.B_Id == branchId)
            .ToList();

    public List<Inventory> GetProductStock(int productId) =>
        GetInventoryByProduct(productId);

    public List<Inventory> GetLowStockProducts() =>
        db.Inventories.AsNoTracking()
            .Include(i => i.P_IdNavigation)
            .Include(i => i.B_IdNavigation)
            .ToList()
            .Where(i => int.TryParse(i.Quantity, out var quantity) && quantity < 10)
            .ToList();

    public List<Inventory> CheckAvailability(int productId, int branchId) =>
        db.Inventories.AsNoTracking()
            .Include(i => i.P_IdNavigation)
            .Include(i => i.B_IdNavigation)
            .Where(i => i.P_Id == productId && i.B_Id == branchId)
            .ToList();

    public List<Inventory> GetInventoryByProduct(int productId) =>
        db.Inventories.AsNoTracking()
            .Include(i => i.P_IdNavigation)
            .Include(i => i.B_IdNavigation)
            .Where(i => i.P_Id == productId)
            .ToList();
}
