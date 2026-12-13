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
        var sale = _context.Sales.Find(s.S_Id) ?? throw new Exception("Sale not found.");
        if (sale.Status != "Pending") throw new Exception("Items can only be changed while sale is pending.");
        if (int.Parse(s.Quantity) <= 0) throw new Exception("Quantity must be greater than zero.");
        if (!_context.Products.Any(p => p.P_Id == s.P_Id)) throw new Exception("Product not found.");
        _context.Sale_Details.Add(s);
        _context.SaveChanges();
    }
    public void RemoveSaleItem(int id)
    {
        var item = _context.Sale_Details.Find(id) ?? throw new Exception("Sale item not found.");
        var sale = _context.Sales.Find(item.S_Id) ?? throw new Exception("Sale not found.");
        if (sale.Status != "Pending") throw new Exception("Items can only be removed while sale is pending.");
        _context.Sale_Details.Remove(item);
        _context.SaveChanges();
    }
    public void CalculateLineItemTotal(int saleDetailId)
    {
        var saleDetail = _context.Sale_Details.Find(saleDetailId);
        if (saleDetail != null)
        {
            saleDetail.Line_Total = (saleDetail.Unit_Price * int.Parse(saleDetail.Quantity)) - saleDetail.Discount + saleDetail.Tax_Amount;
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
        using var transaction = _context.Database.BeginTransaction();
        var sale = _context.Sales.Find(saleId) ?? throw new Exception("Sale not found.");
        if (sale.Status == "Cancelled") throw new Exception("Sale is already cancelled.");

        if (sale.Status == "Completed")
        {
            var originalTransactions = _context.Inv_Trans
                .Where(t => t.Reference_Id == saleId && t.Trans_Type == "Sale")
                .ToList();
            if (originalTransactions.Count == 0)
                throw new Exception("Cannot reverse this sale because its inventory transaction history is missing.");

            var nextId = _context.Inv_Trans.Select(t => (int?)t.T_Id).Max() ?? 0;
            foreach (var original in originalTransactions)
            {
                var inventory = _context.Inventories.FirstOrDefault(i => i.P_Id == original.P_Id && i.B_Id == original.B_Id)
                    ?? throw new Exception("Inventory record not found while cancelling sale.");
                var balance = int.Parse(inventory.Quantity) + int.Parse(original.Quantity);
                inventory.Quantity = balance.ToString();
                inventory.Last_Update = DateOnly.FromDateTime(DateTime.UtcNow).DayNumber;
                _context.Inv_Trans.Add(new Inv_Tran
                {
                    T_Id = ++nextId, P_Id = original.P_Id, B_Id = original.B_Id, User_Id = original.User_Id,
                    Quantity = original.Quantity, Current_Balance = balance.ToString(), Trans_Type = "CancelSale",
                    Reference_Id = saleId, Created_At = DateTime.UtcNow.ToString("O")
                });
            }
        }

        sale.Status = "Cancelled";
        _context.SaveChanges();
        transaction.Commit();
    }

    public void completeSale(int saleId)
    {
        using var transaction = _context.Database.BeginTransaction();
        var sale = _context.Sales.Find(saleId) ?? throw new Exception("Sale not found.");
        if (sale.Status == "Completed") throw new Exception("Sale is already completed.");
        if (sale.Status == "Cancelled") throw new Exception("Cannot complete a cancelled sale.");

        var items = _context.Sale_Details.Where(d => d.S_Id == saleId).ToList();
        if (items.Count == 0) throw new Exception("Sale has no items.");

        var nextId = _context.Inv_Trans.Select(t => (int?)t.T_Id).Max() ?? 0;
        foreach (var item in items)
        {
            var quantity = int.Parse(item.Quantity);
            if (quantity <= 0) throw new Exception("Sale item quantity must be greater than zero.");
            var inventory = _context.Inventories.FirstOrDefault(i => i.P_Id == item.P_Id && i.B_Id == sale.B_Id)
                ?? throw new Exception($"Product {item.P_Id} has no inventory record in this branch.");
            var current = int.Parse(inventory.Quantity);
            if (current < quantity) throw new Exception($"Insufficient stock for product {item.P_Id}.");
            var balance = current - quantity;
            inventory.Quantity = balance.ToString();
            inventory.Last_Update = DateOnly.FromDateTime(DateTime.UtcNow).DayNumber;
            _context.Inv_Trans.Add(new Inv_Tran
            {
                T_Id = ++nextId, P_Id = item.P_Id, B_Id = sale.B_Id, User_Id = sale.User_Id,
                Quantity = quantity.ToString(), Current_Balance = balance.ToString(), Trans_Type = "Sale",
                Reference_Id = saleId, Created_At = DateTime.UtcNow.ToString("O")
            });
        }

        sale.Grand_Total = items.Sum(x => x.Line_Total);
        sale.Status = "Completed";
        _context.SaveChanges();
        transaction.Commit();
    }
    public Sale GetSaleById(int saleId)
    {
        var sale = _context.Sales.Find(saleId);
        if (sale != null)
        {
            return sale;
        }
        else
        {
            throw new Exception("Sale not found.");
        }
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
