using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using project.Services.Interface;

namespace project.Services.Implementation;

public class CategoryService : ICategoryService
{
    private readonly PosDbContext _db;
    public CategoryService(PosDbContext db) => _db = db;

    public void addCategory(Category c) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Category_Save @Id={null}, @Name={c.C_Name}, @Description={c.Description}");

    public void deleteCategory(int id) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Category_Delete @Id={id}");

    public List<Category> GetAllCategories() =>
        _db.Categories.FromSqlInterpolated($"EXEC dbo.usp_Category_Get @Id={null}").AsNoTracking().ToList();

    public Category searchCategory(int id) =>
        _db.Categories.FromSqlInterpolated($"EXEC dbo.usp_Category_Get @Id={id}").AsNoTracking().FirstOrDefault()
        ?? throw new InvalidOperationException("Category not found.");

    public void updateCategory(int id, Category c) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Category_Save @Id={id}, @Name={c.C_Name}, @Description={c.Description}");

    public List<Product> GetProductsByCategory(int categoryId) =>
        _db.Products.FromSqlInterpolated($"EXEC dbo.usp_Category_GetProducts @CategoryId={categoryId}").AsNoTracking().ToList();
}
