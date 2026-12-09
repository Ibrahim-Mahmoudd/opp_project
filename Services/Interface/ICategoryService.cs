using project.Models;

namespace project.Services.Interface;

public interface ICategoryService
{
    void addCategory(Category c);
    List<Category> GetAllCategories();
    Category searchCategory(int id);
    void updateCategory(int id, Category c);
    void deleteCategory(int id);
    List<Product> GetProductsByCategory(int categoryId);
}
