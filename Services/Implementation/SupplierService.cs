using project.Models;
using project.Data;
using project.Services.Interface;
using System.Data.Entity;
namespace project.Services.Implementation;

public class SupplierService : ISupplierService
{
    private readonly PosDbContext db;
    public SupplierService(PosDbContext db)
    {
        this.db = db;
    }
    public void AddSupplier(Supplier s)
    {
        s.S_Id = 0;
        db.Suppliers.Add(s);
        db.SaveChanges();
    }
    public List<Supplier> GetAllSuppliers()
    {
        return db.Suppliers.ToList();
    }
    public Supplier SearchSupplierById(int id)
    {
        var supplier = db.Suppliers.Find(id);
        if (supplier != null)
        {
            return supplier;
        }
        else
        {
            throw new Exception("Supplier not found.");
        }
    }
    public void UpdateSupplier(int id, Supplier s)
    {
        var supplier = db.Suppliers.Find(s.S_Id);
        if (supplier != null)
        {
            supplier.S_Name = s.S_Name;
            supplier.Phone = s.Phone;
            supplier.Email = s.Email;
            supplier.Address = s.Address;
           supplier.Purchases = s.Purchases;

            db.SaveChanges();
        }
        else
        {
            throw new Exception("Supplier not found.");
        }
    }
    public void DeleteSupplier(int id)
    {
        var supplier = db.Suppliers.Find(id);
        if (supplier != null)
        {
            db.Suppliers.Remove(supplier);
            db.SaveChanges();
        }
        else
        {
            throw new Exception("Supplier not found.");
        }
    }
    public List<Purchase> GetSupplierPurchases(int supplierId)
    {
        var supplier = db.Suppliers.Include(s => s.Purchases).FirstOrDefault(s => s.S_Id == supplierId);
        if (supplier != null)
        {
            return supplier.Purchases.ToList();
        }
        else
        {
            throw new Exception("Supplier not found.");
        }
    }
   
}
