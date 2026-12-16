using project.Models;

namespace project.Services.Interface;

public interface IProductService
{
    void addProduct(Product p);
    void deleteProduct(int id);
    void updateProduct(int id , Product p);
    Product? searchProduct(int id);
    List<Product> viewAllProducts();
    List<Product> GetProductsByCategory(int categoryId);
}
