using Microsoft.EntityFrameworkCore;
using project.Models;
using project.Data;
using project.Services.Interface;

namespace project.Services.Implementation;

public class SupplierService : ISupplierService
{
    private readonly PosDbContext _db;
    public SupplierService(PosDbContext db) => _db = db;

    public void AddSupplier(Supplier s) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Supplier_Save @Id={null}, @Name={s.S_Name}, @Phone={s.Phone}, @Address={s.Address}, @Email={s.Email}, @TaxNo={s.Tax_No}");

    public List<Supplier> GetAllSuppliers() =>
        _db.Suppliers.FromSqlInterpolated($"EXEC dbo.usp_Supplier_Get @Id={null}").AsNoTracking().ToList();

    public Supplier SearchSupplierById(int id) =>
        _db.Suppliers.FromSqlInterpolated($"EXEC dbo.usp_Supplier_Get @Id={id}").AsNoTracking().FirstOrDefault()
        ?? throw new InvalidOperationException("Supplier not found.");

    public void UpdateSupplier(int id, Supplier s) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Supplier_Save @Id={id}, @Name={s.S_Name}, @Phone={s.Phone}, @Address={s.Address}, @Email={s.Email}, @TaxNo={s.Tax_No}");

    public void DeleteSupplier(int id) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Supplier_Delete @Id={id}");

    public List<Purchase> GetSupplierPurchases(int supplierId) =>
        _db.Purchases.FromSqlInterpolated($"EXEC dbo.usp_Supplier_GetPurchases @SupplierId={supplierId}").AsNoTracking().ToList();
}
