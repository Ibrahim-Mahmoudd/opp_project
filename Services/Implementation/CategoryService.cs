using project.Data;
using project.Models;
using project.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace project.Services.Implementation;

public class CategoryService : ICategoryService
{
    private readonly PosDbContext db;
    public CategoryService(PosDbContext db)
    {
        this.db = db;
    }

    public void addCategory(Category c)
    {
        c.C_Id = 0;
        db.Categories.Add(c);
        db.SaveChanges();
    }
    public void deleteCategory(int id)
    {
        var category = db.Categories.Find(id);
        if (category != null)
        {
            db.Categories.Remove(category);
            db.SaveChanges();
        }
        else
        {
            throw new Exception("Category not found.");
        }
    }
    public List<Category> GetAllCategories()
    {
        return db.Categories.ToList();
    }
    public Category searchCategory(int id)
    {
        var category = db.Categories.Find(id);
        if (category != null)
        {
            return category;

        }
        else
        {
            throw new Exception("Category not found.");
        }
    }
    public void updateCategory(int id, Category c)
    {
        var category = db.Categories.Find(id);

        if (category != null)
        {
            category.C_Name = c.C_Name;
            category.Description = c.Description;
            db.SaveChanges();
        }
        else
        {
            throw new Exception("Category not found.");
        }


        
    }
    public List<Product> GetProductsByCategory(int categoryId)
    {
        var category = db.Categories.Find(categoryId);
        if (category != null)
        {
            return category.Products.ToList();
        }
        else
        {
            throw new Exception("Category not found."); 
        }
    }
}
