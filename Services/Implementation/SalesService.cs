using project.Models;
using project.Data;
using project.Services.Interface;
using Microsoft.EntityFrameworkCore;


namespace project.Services.Implementation;

public class SalesService : ISalesService
{
    private readonly PosDbContext _context;
    public SalesService(PosDbContext context)
    {
        _context = context;
    }
    public void createsales(Sale s)
    {
        _context.Sales.Add(s);
        _context.SaveChanges();
    }
    public void AddSaleItem(Sale_Detail s)
    {
        if (s.Quantity <= 0m)
        {
            throw new ArgumentException("Quantity must be a positive whole number.");
        }

        s.Line_Total = checked((int)Math.Round((s.Unit_Price * s.Quantity) - s.Discount + s.Tax_Amount, MidpointRounding.AwayFromZero));
        _context.Sale_Details.Add(s);
        _context.SaveChanges();
        calculateTotal(s.S_Id);
    }
    public void RemoveSaleItem (int id)
    {
        var item = _context.Sale_Details.Find(id);
        if (item != null)
        {
            _context.Sale_Details.Remove(item);
            _context.SaveChanges();
        }
    }
    public void CalculateLineItemTotal(int saleDetailId)
    {
        var saleDetail = _context.Sale_Details.Find(saleDetailId);
        if (saleDetail != null)
        {
            saleDetail.Line_Total = checked((int)Math.Round((saleDetail.Unit_Price * saleDetail.Quantity) - saleDetail.Discount + saleDetail.Tax_Amount, MidpointRounding.AwayFromZero));
            _context.SaveChanges();
        }
    }
    public void calculateTotal(int saleId)
    {
        var sale = _context.Sales.Find(saleId);
        if (sale != null)
        {
            sale.Grand_Total = _context.Sale_Details.Where(sd => sd.S_Id == saleId).Sum(sd => sd.Line_Total);
            _context.SaveChanges();
        }
    }
    public void cancelSale(int saleId)
    {
        var sale = _context.Sales.Find(saleId);
        if (sale != null)
        {
            sale.Status = "Cancelled";
            _context.SaveChanges();
        }
    }
    public void completeSale(int saleId)
    {
        var sale = _context.Sales.Find(saleId);
        if (sale != null)
        {
            sale.Status = "Completed";
            _context.SaveChanges();
        }
    }
    public Sale GetSaleById(int saleId)
    {
        var sale = _context.Sales
            .Include(item => item.Sale_Details)
            .ThenInclude(item => item.P_IdNavigation)
            .FirstOrDefault(item => item.S_Id == saleId);
        if (sale != null)
        {
            return sale;
        }
        throw new Exception("Sale not found.");
    }
    public List<Sale> GetAllSales()
    {
        return _context.Sales.ToList();
    }
    public List<Sale> GetSalesByBranch(int branchId)
    {
        return _context.Sales.Where(s => s.B_Id == branchId).ToList();
    }
    public List<Sale> GetSalesByDateRange(DateOnly startDate, DateOnly endDate)
    {
        return _context.Sales.Where(s => s.Sale_Date >= startDate && s.Sale_Date <= endDate).ToList();
    }
}
