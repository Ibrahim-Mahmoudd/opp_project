using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using project.Services.Interface;

namespace project.Services.Implementation;

public class CustomerService : ICustomerService
{
    private readonly PosDbContext _db;
    public CustomerService(PosDbContext db) => _db = db;

    public void addCustomer(Customer c) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Customer_Save @Id={null}, @Name={c.Name}, @Address={c.Address}, @Phone={c.Phone}, @BranchId={c.B_Id}");

    public void deleteCustomer(int id) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Customer_Delete @Id={id}");

    public void updateCustomer(int id, Customer c) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Customer_Save @Id={id}, @Name={c.Name}, @Address={c.Address}, @Phone={c.Phone}, @BranchId={c.B_Id}");

    public Customer searchCustomer(int id) =>
        _db.Customers.FromSqlInterpolated($"EXEC dbo.usp_Customer_Get @Id={id}").AsNoTracking().FirstOrDefault()
        ?? throw new InvalidOperationException("Customer not found.");

    public List<Customer> viewAllCustomers() =>
        _db.Customers.FromSqlInterpolated($"EXEC dbo.usp_Customer_Get @Id={null}").AsNoTracking().ToList();

    public List<Sale> getcustomersales(int customerId) =>
        _db.Sales.FromSqlInterpolated($"EXEC dbo.usp_Customer_GetSales @CustomerId={customerId}").AsNoTracking().ToList();
}
