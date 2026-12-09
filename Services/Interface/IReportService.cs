using project.Models;
using project.Data;
using Microsoft.AspNetCore.Mvc;
namespace project.Services.Interface;

public interface IReportService
{
    Task<List<object>> GetDailySalesReport(DateOnly date);
    Task<List<Sale>> GetMonthlySalesReport(int year, int month);
    void GetSalesByBranchReport(int branchId);
    List<Product> GetTopSellingProducts();
    List<Product> GetLowStockReport();
    List<Purchase> GetPurchaseReport();
    void GetProfitReport();
    List<Inventory> GetInventoryReport();

}
