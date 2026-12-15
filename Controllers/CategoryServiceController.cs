using project.Models;
using project.Services.Interface;
using project.Services.Implementation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

    [HttpGet]
    public IActionResult CreateCategory()
    {
        return View(new Category());
    }

    // Post: /CategoryService/addCategory
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult addCategory(Category c)
    {
        if (!ModelState.IsValid)
        {
            return View("CreateCategory", c);
        }
        try
        {
            _categoryService.addCategory(c);
            TempData["SuccessMessage"] = "Category created successfully.";
            return RedirectToAction(nameof(viewAllCategories));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View("CreateCategory", c);
        }
    }
    
    // POST: /CategoryService/deleteCategory/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult deleteCategory(int id)
    {
        if (!ModelState.IsValid)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });

        }
        try
        {
            _categoryService.deleteCategory(id);
            TempData["SuccessMessage"] = "Category deleted successfully.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(viewAllCategories));
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult updateCategory(int id, Category c)
    {
        if (id != c.C_Id)
        {
            ModelState.AddModelError(string.Empty, "The category ID does not match the submitted category.");
        }
        if (!ModelState.IsValid)
        {
            return View("~/Views/CategoryService/SearchCategory.cshtml", c);
        }
        try
        {
            _categoryService.updateCategory(id, c);
            TempData["SuccessMessage"] = "Category updated successfully.";
            return RedirectToAction(nameof(viewAllCategories));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View("~/Views/CategoryService/SearchCategory.cshtml", c);
        }
    }

    // GET: /CategoryService/searchCategory/{id}
    [HttpGet]
    public IActionResult searchCategory(int id)
    {
        if (!ModelState.IsValid)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
        try
        {
            var category = _categoryService.searchCategory(id);
            return View("SearchCategory", category);
        }
        catch (Exception ex)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
    }

    // GET: /CategoryService/viewAllCategories
    [HttpGet]
    public IActionResult viewAllCategories()
    {
        if (!ModelState.IsValid)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
        try
        {
            var categories = _categoryService.GetAllCategories();
            return View(categories);
        }
        catch (Exception ex)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
    }

    // GET: /CategoryService/GetProductsByCategory/{categoryId}
    [HttpGet]
    public IActionResult GetProductsByCategory(int categoryId)
    {
        if (!ModelState.IsValid)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
        try
        {
            var category = db.Categories.FirstOrDefault(item => item.C_Id == categoryId);
            if (category == null)
            {
                throw new InvalidOperationException("Category not found.");
            }
            var products = db.Products
                .Include(product => product.C_IdNavigation)
                .Where(product => product.C_Id == categoryId)
                .ToList();
            ViewBag.CategoryName = category.C_Name;
            return View("GetProductsByCategory", products);
        }
        catch (Exception ex)
        {   
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
    }
}
