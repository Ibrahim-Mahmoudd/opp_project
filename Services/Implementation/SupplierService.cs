using Microsoft.EntityFrameworkCore;
using project.Models;
using project.Data;
using project.Services.Interface;

namespace project.Services.Implementation;

public class SupplierService : ISupplierService
{
    private readonly PosDbContext db;
    public SupplierService(PosDbContext db) => this.db = db;

    public void AddSupplier(Supplier s) { db.Suppliers.Add(s); db.SaveChanges(); }
    public List<Supplier> GetAllSuppliers() => db.Suppliers.AsNoTracking().ToList();

    public Supplier SearchSupplierById(int id)
        => db.Suppliers.Find(id) ?? throw new Exception("Supplier not found.");

    public void UpdateSupplier(int id, Supplier s)
    {
        var supplier = db.Suppliers.Find(id) ?? throw new Exception("Supplier not found.");
        supplier.S_Name = s.S_Name;
        supplier.Phone = s.Phone;
        supplier.Email = s.Email;
        supplier.Address = s.Address;
        supplier.Tax_No = s.Tax_No;
        db.SaveChanges();
    }

    public void DeleteSupplier(int id)
    {
        var supplier = db.Suppliers.Find(id) ?? throw new Exception("Supplier not found.");
        db.Suppliers.Remove(supplier);
        db.SaveChanges();
    }

    public List<Purchase> GetSupplierPurchases(int supplierId)
    {
        var supplier = db.Suppliers.Include(s => s.Purchases).FirstOrDefault(s => s.S_Id == supplierId)
            ?? throw new Exception("Supplier not found.");
        return supplier.Purchases.ToList();
    }
}
