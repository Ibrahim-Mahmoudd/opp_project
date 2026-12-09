using project.Models;
using project.Data;
namespace project.Services.Interface;

public interface ISupplierService
{
    void AddSupplier(Supplier s);
    List<Supplier> GetAllSuppliers();
    Supplier SearchSupplierById(int id);
    void UpdateSupplier(int id,Supplier s);
    void DeleteSupplier(int id);
    List<Purchase> GetSupplierPurchases(int supplierId);
}
