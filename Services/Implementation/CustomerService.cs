using project.Models;
using project.Services.Interface;
using Microsoft.EntityFrameworkCore ;

using project.Data;


namespace project.Services.Implementation;

public class CustomerService : ICustomerService
{
    private readonly PosDbContext db;
    public CustomerService(PosDbContext db)
    {
        this.db = db;
    }
    public void addCustomer(Customer c)
    {
        c.C_Id = 0;
        db.Customers.Add(c);
        db.SaveChanges();
    }

    public void deleteCustomer(int id)
    {
        var customer = db.Customers.Find(id);
        if (customer != null)
        {
            db.Customers.Remove(customer);
            db.SaveChanges();
        }
        else
        {
            throw new Exception("Customer not found.");
        }
        
    }

    public void updateCustomer(int id , Customer c)
    {
        var customer = db.Customers.Find(id);
        if (customer != null)
        {
            customer.Name = c.Name;
            customer.Address = c.Address;
            customer.Phone = c.Phone;
            customer.B_Id = c.B_Id;

            db.SaveChanges();
        }
        else
        {
            throw new Exception("Customer not found.");
        }
        
    }

    public Customer searchCustomer(int id)
    {
        var customer = db.Customers.Find(id);
        if (customer != null)
        {
            return customer;
        }
        else
        {
            throw new Exception("Customer not found.");
        }
        
    }
    public List<Customer> viewAllCustomers()
    {
        return db.Customers.ToList();
    }
    public List<Sale> getcustomersales(int customerId)
    {
        var customer = db.Customers.Include(c => c.Sales).FirstOrDefault(c => c.C_Id == customerId);
        if (customer != null)
        {
            var sales = customer.Sales;
            return sales.ToList();
        }
        else
        {
            throw new Exception("Customer not found.");
        }
    }

}
