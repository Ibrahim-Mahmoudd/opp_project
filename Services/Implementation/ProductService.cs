namespace project.Services.Implementation;
using project.Models;
using project.Services.Interface;
using Microsoft.EntityFrameworkCore.SqlServer;
using project.Data;
using System.Runtime.Intrinsics.Arm;

public class ProductService : IProductService
{
    private IProductService _productService;
    readonly PosDbContext db;
    public ProductService(PosDbContext db)
    {
        this.db = db;
    }
    void IProductService.addProduct(Product p)
    {
        db.Products.Add(p);
        db.SaveChanges();
        
    }
    void IProductService.deleteProduct(int id)
    {   
        var product = db.Products.Find(id);
        if (product != null)
        {
            db.Products.Remove(product);
            db.SaveChanges();
        }
        else
        {
            throw new Exception("Product not found.");
        }
        
    }
    void IProductService.updateProduct(int id , Product p)
    {
        var product = db.Products.Find(id);
        if (product != null)
        {
            product.P_Name = p.P_Name;
            product.Cost_Price = p.Cost_Price;
            product.Selling_Price = p.Selling_Price;
            product.Tax_Rate = p.Tax_Rate;

            var category = db.Categories.FirstOrDefault(c => c.C_Id == p.C_Id);
            if (category != null)
            {
                product.C_Id = p.C_Id;
            }
            else
            {
                throw new Exception("Category not found.");
            }
            db.SaveChanges();
        }
        else
        {
            throw new Exception("Product not found.");  
        }
    }
    Product IProductService.searchProduct(int id)
    {
        var product = db.Products.Find(id);
        if (product != null)
        {
            return product;
        }
        else
        {
            throw new Exception("Product not found.");
        }
    }
    List<Product> IProductService.viewAllProducts()
    {
        return db.Products.ToList();
    }
    List<Product> IProductService.GetProductsByCategory(int categoryId)
    {
        var products = db.Products.Where(p => p.C_Id == categoryId).ToList();
        return products;
    }
}
