using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using project.Services.Interface;

namespace project.Services.Implementation;

public class ProductService : IProductService
{
    private readonly PosDbContext _db;
    public ProductService(PosDbContext db) => _db = db;

    void IProductService.addProduct(Product p) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Product_Save @Id={null}, @Name={p.P_Name}, @CostPrice={p.Cost_Price}, @SellingPrice={p.Selling_Price}, @TaxRate={p.Tax_Rate}, @CategoryId={p.C_Id}");

    void IProductService.deleteProduct(int id) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Product_Delete @Id={id}");

    void IProductService.updateProduct(int id, Product p) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Product_Save @Id={id}, @Name={p.P_Name}, @CostPrice={p.Cost_Price}, @SellingPrice={p.Selling_Price}, @TaxRate={p.Tax_Rate}, @CategoryId={p.C_Id}");

    Product? IProductService.searchProduct(int id) =>
        _db.Products.FromSqlInterpolated($"EXEC dbo.usp_Product_Get @Id={id}, @CategoryId={null}").AsNoTracking().FirstOrDefault();

    List<Product> IProductService.viewAllProducts() =>
        _db.Products.FromSqlInterpolated($"EXEC dbo.usp_Product_Get @Id={null}, @CategoryId={null}").AsNoTracking().ToList();

    List<Product> IProductService.GetProductsByCategory(int categoryId) =>
        _db.Products.FromSqlInterpolated($"EXEC dbo.usp_Product_Get @Id={null}, @CategoryId={categoryId}").AsNoTracking().ToList();
}
