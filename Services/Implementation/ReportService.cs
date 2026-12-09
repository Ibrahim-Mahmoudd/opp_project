using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using project.Services.Interface;

namespace project.Services.Implementation;

public class ReportService : IReportService
{
    private readonly PosDbContext db;

    public ReportService(PosDbContext db)
    {
        this.db = db;
    }

    public async Task<List<object>> GetDailySalesReport(DateOnly date)
    {
        var sales = await db.Sales
            .Where(s => s.Sale_Date == date)
            .Select(s => new
            {
                SaleId = s.S_Id,
                SaleDate = s.Sale_Date,
                Status = s.Status,
                SubTotal = s.Sub_Total,
                Discount = s.Discount,
                TaxAmount = s.Tax_Amount,
                GrandTotal = s.Grand_Total,
                CustomerId = s.C_Id,
                UserId = s.User_Id,
                BranchId = s.B_Id
            })
            .ToListAsync<object>();

        return sales;
    }

    public async Task<List<Sale>> GetMonthlySalesReport(int year, int month)
    {
        var startDate = new DateOnly(year, month, 1);
        var endDate = startDate.AddMonths(1);

        return await db.Sales
            .Where(s => s.Sale_Date >= startDate && s.Sale_Date < endDate)
            .ToListAsync();
    }

    public void GetSalesByBranchReport(int branchId)
    {
        // Implementation for sales by branch report
    }

    public List<Product> GetTopSellingProducts()
    {
        return new List<Product>();
    }

    public List<Product> GetLowStockReport()
    {
        return new List<Product>();
    }

    public List<Purchase> GetPurchaseReport()
    {
        return new List<Purchase>();
    }

    public void GetProfitReport()
    {
        // Implementation for profit report
    }

    public List<Inventory> GetInventoryReport()
    {
        return new List<Inventory>();
    }
}