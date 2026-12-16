using project.Models;
using project.Data;
using project.Services.Interface;

namespace project.Services.Interface;

public interface IInventoryService
{
    List<Inventory> GetAllInventoryItems(int? productId = null, int? branchId = null);
    List<Inventory> GetInventoryByBranch (int branchId) ;
    List<Inventory> GetProductStock (int productId) ;
    List<Inventory> GetLowStockProducts () ;
    List<Inventory> CheckAvailability (int productId, int branchId) ;
    List<Inventory> GetInventoryByProduct (int productId) ;
}
