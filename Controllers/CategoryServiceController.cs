using project.Models;
using project.Services.Interface;
using project.Services.Implementation;
using Microsoft.AspNetCore.Mvc;
using project.Data;
namespace project.Controllers;

public class CategoryServiceController : Controller 
{
    private readonly PosDbContext db;
    private readonly ICategoryService _categoryService;
    
    public CategoryServiceController(ICategoryService categoryService, PosDbContext context)
    {
        _categoryService = categoryService;
        db = context;
    }

    [HttpPost]
    public IActionResult addCategory(Category c)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
           var addedCategory = _categoryService.addCategory(c);
            return Ok(new { message = "Category created successfully.", data = addedCategory });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    [HttpGet]
    public IActionResult deleteCategory(int id)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);

        }
        try
        {
            _categoryService.deleteCategory(id);
            return Ok(new { message = "Category deleted successfully." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }

    }
    [HttpGet]
    public IActionResult updateCategory(int id, Category c)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var updatedCategory = _categoryService.updateCategory(id, c);
            return Ok(new { message = "Category updated successfully.", data = updatedCategory });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    [HttpGet]
    public IActionResult searchCategory(int id)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var category = _categoryService.searchCategory(id);
            return Ok(new { message = "Category found.", data = category });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    [HttpGet]
    public IActionResult viewAllCategories()
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var categories = _categoryService.GetAllCategories();
            return Ok(new { message = "Categories retrieved successfully.", data = categories });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    [HttpGet]
    public IActionResult GetProductsByCategory(int categoryId)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var products = _categoryService.GetProductsByCategory(categoryId);
            return Ok(new { message = "Products retrieved successfully.", data = products });
        }
        catch (Exception ex)
        {   
            return BadRequest(new { error = ex.Message });
        }
    }
}
