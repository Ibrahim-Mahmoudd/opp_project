using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using project.Services.Interface;

namespace project.Services.Implementation;

public class SalesService : ISalesService
{
    private readonly PosDbContext _db;
    public SalesService(PosDbContext db) => _db = db;

    public void createsales(Sale sale)
    {
        var details = sale.Sale_Details?.Select(d => new { P_Id = d.P_Id, Quantity = d.Quantity }).ToList() ?? new();
        var json = JsonSerializer.Serialize(details);
        _db.Database.SqlQuery<int>($@"
            EXEC dbo.usp_Sale_Create
                @SaleDate={sale.Sale_Date},
                @CustomerId={sale.C_Id},
                @UserId={sale.User_Id},
                @BranchId={sale.B_Id},
                @DetailsJson={json}").Single();
    }

    public void AddSaleItem(Sale_Detail item) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Sale_AddItem @SaleId={item.S_Id}, @ProductId={item.P_Id}, @Quantity={item.Quantity}");

    public void RemoveSaleItem(int id, int saleId) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Sale_RemoveItem @SaleId={saleId}, @DetailId={id}");

    public void CalculateLineItemTotal(int saleDetailId) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Sale_CalculateLineTotal @DetailId={saleDetailId}");

    public void calculateTotal(int saleId) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Sale_RecalculateTotals @SaleId={saleId}");

    public void cancelSale(int saleId) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Sale_Cancel @SaleId={saleId}");

    public void completeSale(int saleId) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Sale_Complete @SaleId={saleId}");

    public Sale GetSaleById(int saleId)
    {
        var sale = _db.Sales
            .FromSqlInterpolated($"EXEC dbo.usp_Sale_Get @Id={saleId}, @BranchId={null}, @StartDate={null}, @EndDate={null}")
            .AsNoTracking().SingleOrDefault()
            ?? throw new InvalidOperationException("Sale not found.");
        HydrateSales(new List<Sale> { sale });
        return sale;
    }

    public List<Sale> GetAllSales()
    {
        var rows = _db.Sales
            .FromSqlInterpolated($"EXEC dbo.usp_Sale_Get @Id={null}, @BranchId={null}, @StartDate={null}, @EndDate={null}")
            .AsNoTracking().ToList();
        return HydrateSales(rows);
    }

    public List<Sale> GetSalesByBranch(int branchId)
    {
        var rows = _db.Sales
            .FromSqlInterpolated($"EXEC dbo.usp_Sale_Get @Id={null}, @BranchId={branchId}, @StartDate={null}, @EndDate={null}")
            .AsNoTracking().ToList();
        return HydrateSales(rows);
    }

    public List<Sale> GetSalesByDateRange(DateOnly startDate, DateOnly endDate)
    {
        if (startDate > endDate) throw new ArgumentException("Start date must not be after end date.");
        var rows = _db.Sales
            .FromSqlInterpolated($"EXEC dbo.usp_Sale_Get @Id={null}, @BranchId={null}, @StartDate={startDate}, @EndDate={endDate}")
            .AsNoTracking().ToList();
        return HydrateSales(rows);
    }

    private List<Sale> HydrateSales(List<Sale> sales)
    {
        if (sales.Count == 0) return sales;

        var saleIds = sales.Select(x => x.S_Id).ToArray();
        var customerIds = sales.Select(x => x.C_Id).Distinct().ToArray();
        var branchIds = sales.Select(x => x.B_Id).Distinct().ToArray();
        var userIds = sales.Select(x => x.User_Id).Distinct().ToArray();

        var customers = _db.Customers.AsNoTracking().Where(x => customerIds.Contains(x.C_Id)).ToDictionary(x => x.C_Id);
        var branches = _db.Branches.AsNoTracking().Where(x => branchIds.Contains(x.B_Id)).ToDictionary(x => x.B_Id);
        var users = _db.Users.AsNoTracking().Where(x => userIds.Contains(x.User_Id)).ToDictionary(x => x.User_Id);
        var details = _db.Sale_Details.AsNoTracking()
            .Where(x => saleIds.Contains(x.S_Id))
            .Include(x => x.P_IdNavigation)
            .ToList()
            .GroupBy(x => x.S_Id)
            .ToDictionary(g => g.Key, g => g.ToList());

        foreach (var sale in sales)
        {
            sale.C_IdNavigation = customers[sale.C_Id];
            sale.B_IdNavigation = branches[sale.B_Id];
            sale.User = users[sale.User_Id];
            sale.Sale_Details = details.GetValueOrDefault(sale.S_Id) ?? new List<Sale_Detail>();
            foreach (var detail in sale.Sale_Details)
                detail.S_IdNavigation = sale;
        }
        return sales;
    }
}
