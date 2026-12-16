using project.Models;
using project.Data;
using project.Services.Interface;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Globalization;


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
        using var transaction = _context.Database.BeginTransaction(IsolationLevel.Serializable);
        s.S_Id = 0;
        if (s.Sale_Date == default)
        {
            throw new InvalidOperationException("A valid sale date is required.");
        }

        var cashierRoleIds = _context.Roles
            .Where(role => role.R_Name.ToUpper() == "CASHIER")
            .Select(role => role.R_Id)
            .ToList();
        if (cashierRoleIds.Count == 0 || !_context.Users.Any(user =>
                user.User_Id == s.User_Id &&
                user.B_Id == s.B_Id &&
                cashierRoleIds.Contains(user.R_Id)))
        {
            throw new InvalidOperationException("Select a cashier assigned to the selected branch.");
        }

        if (!_context.Customers.Any(customer => customer.C_Id == s.C_Id) ||
            !_context.Branches.Any(branch => branch.B_Id == s.B_Id))
        {
            throw new InvalidOperationException("Select an existing customer and branch.");
        }

        var details = s.Sale_Details?
            .Where(detail => detail.P_Id > 0 && detail.Quantity > 0m)
            .ToList() ?? new List<Sale_Detail>();
        s.Sale_Details = details;
        if (details.Count == 0)
        {
            throw new InvalidOperationException("Add at least one product to the sale.");
        }

        foreach (var detail in details)
        {
            detail.SD_Id = 0;
            detail.S_Id = 0;
            detail.S_IdNavigation = s;
            if (detail.Quantity <= 0m)
            {
                throw new ArgumentOutOfRangeException(nameof(detail.Quantity), "Item quantity must be greater than zero.");
            }

            var product = _context.Products.Find(detail.P_Id)
                ?? throw new InvalidOperationException($"Product #{detail.P_Id} was not found.");
            if (product.Selling_Price < 0 || product.Tax_Rate < 0)
            {
                throw new InvalidOperationException($"Product #{product.P_Id} has an invalid price or tax rate.");
            }

            detail.Unit_Price = product.Selling_Price;
            detail.Discount = 0;
            detail.Tax_Amount = checked((int)Math.Round(
                detail.Unit_Price * detail.Quantity * product.Tax_Rate / 100m,
                MidpointRounding.AwayFromZero));
            detail.Line_Total = checked((int)Math.Round(
                detail.Unit_Price * detail.Quantity + detail.Tax_Amount,
                MidpointRounding.AwayFromZero));
        }

        s.Status = "Open";
        s.Sub_Total = checked((int)Math.Round(
            details.Sum(detail => detail.Unit_Price * detail.Quantity),
            MidpointRounding.AwayFromZero));
        s.Discount = details.Sum(detail => detail.Discount);
        s.Tax_Amount = details.Sum(detail => detail.Tax_Amount);
        s.Grand_Total = details.Sum(detail => detail.Line_Total);
        _context.Sales.Add(s);
        _context.SaveChanges();
        transaction.Commit();
    }
    public void AddSaleItem(Sale_Detail s)
    {
        if (s.Quantity <= 0m)
        {
            throw new ArgumentException("Quantity must be greater than zero.");
        }

        using var transaction = _context.Database.BeginTransaction(IsolationLevel.Serializable);
        s.SD_Id = 0;
        var sale = _context.Sales.Find(s.S_Id)
            ?? throw new InvalidOperationException("Sale not found.");
        if (!string.Equals(sale.Status, "Open", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Items can only be added to an open sale.");
        }

        var product = _context.Products.Find(s.P_Id)
            ?? throw new InvalidOperationException("Product not found.");
        if (product.Selling_Price < 0 || product.Tax_Rate < 0)
        {
            throw new InvalidOperationException($"Product #{product.P_Id} has an invalid price or tax rate.");
        }
        s.Unit_Price = product.Selling_Price;
        s.Discount = 0;
        s.Tax_Amount = checked((int)Math.Round(
            s.Unit_Price * s.Quantity * product.Tax_Rate / 100m,
            MidpointRounding.AwayFromZero));
        var lineTotal = s.Unit_Price * s.Quantity + s.Tax_Amount;
        s.Line_Total = checked((int)Math.Round(lineTotal, MidpointRounding.AwayFromZero));
        _context.Sale_Details.Add(s);
        _context.SaveChanges();
        calculateTotal(s.S_Id);
        transaction.Commit();
    }
    public void RemoveSaleItem(int id, int saleId)
    {
        using var transaction = _context.Database.BeginTransaction(IsolationLevel.Serializable);
        var sale = _context.Sales.Find(saleId)
            ?? throw new InvalidOperationException("Sale not found.");
        if (!string.Equals(sale.Status, "Open", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Items can only be removed from an open sale.");
        }

        var item = _context.Sale_Details
            .SingleOrDefault(detail => detail.SD_Id == id && detail.S_Id == saleId)
            ?? throw new InvalidOperationException("Sale item not found.");
        _context.Sale_Details.Remove(item);
        _context.SaveChanges();
        RecalculateSaleTotals(sale);
        _context.SaveChanges();
        transaction.Commit();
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
            RecalculateSaleTotals(sale);
            _context.SaveChanges();
        }
    }

    private void RecalculateSaleTotals(Sale sale)
    {
        var details = _context.Sale_Details
            .Where(item => item.S_Id == sale.S_Id)
            .ToList();

        sale.Sub_Total = checked((int)Math.Round(
            details.Sum(item => item.Unit_Price * item.Quantity),
            MidpointRounding.AwayFromZero));
        sale.Discount = details.Sum(item => item.Discount);
        sale.Tax_Amount = details.Sum(item => item.Tax_Amount);
        sale.Grand_Total = details.Sum(item => item.Line_Total);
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
        using var transaction = _context.Database.BeginTransaction(IsolationLevel.Serializable);
        var sale = _context.Sales
            .Include(item => item.Sale_Details)
            .SingleOrDefault(item => item.S_Id == saleId)
            ?? throw new InvalidOperationException("Sale not found.");

        if (!string.Equals(sale.Status, "Open", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Only an open sale can be completed.");
        }

        var quantitiesByProduct = sale.Sale_Details
            .GroupBy(item => item.P_Id)
            .Select(group => new { ProductId = group.Key, Quantity = group.Sum(item => item.Quantity) })
            .ToList();
        if (quantitiesByProduct.Count == 0)
        {
            throw new InvalidOperationException("A sale must contain at least one item before it can be completed.");
        }

        RecalculateSaleTotals(sale);

        var inventoryByProduct = new Dictionary<int, Inventory>();
        foreach (var item in quantitiesByProduct)
        {
            var inventory = _context.Inventories
                .SingleOrDefault(record => record.B_Id == sale.B_Id && record.P_Id == item.ProductId);
            if (inventory == null || inventory.Quantity < item.Quantity)
            {
                throw new InvalidOperationException($"Insufficient stock for product #{item.ProductId} at this branch.");
            }

            inventoryByProduct.Add(item.ProductId, inventory);
        }

        foreach (var item in quantitiesByProduct)
        {
            var inventory = inventoryByProduct[item.ProductId];
            inventory.Quantity -= item.Quantity;
            inventory.Last_Update = int.Parse(DateTime.Today.ToString("yyyyMMdd", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);

            _context.Inv_Trans.Add(new Inv_Tran
            {
                Trans_Type = "Sale",
                Quantity = item.Quantity,
                Current_Balance = inventory.Quantity,
                Reference_Id = sale.S_Id,
                Created_At = DateTime.Now.ToString("O", CultureInfo.InvariantCulture),
                B_Id = sale.B_Id,
                P_Id = item.ProductId,
                User_Id = sale.User_Id
            });
        }

        sale.Status = "Completed";
        _context.SaveChanges();
        transaction.Commit();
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
        return _context.Sales
            .Include(sale => sale.C_IdNavigation)
            .Include(sale => sale.B_IdNavigation)
            .OrderByDescending(sale => sale.Sale_Date)
            .ToList();
    }
    public List<Sale> GetSalesByBranch(int branchId)
    {
        return _context.Sales
            .Where(sale => sale.B_Id == branchId)
            .Include(sale => sale.C_IdNavigation)
            .Include(sale => sale.B_IdNavigation)
            .OrderByDescending(sale => sale.Sale_Date)
            .ToList();
    }
    public List<Sale> GetSalesByDateRange(DateOnly startDate, DateOnly endDate)
    {
        return _context.Sales.Where(s => s.Sale_Date >= startDate && s.Sale_Date <= endDate).ToList();
    }
}
