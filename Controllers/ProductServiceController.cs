using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using project.Services.Interface;
namespace project.Controllers;

public class ProductServiceController : Controller
{
    private readonly IProductService _productService;
    private readonly PosDbContext _db;

    public ProductServiceController(IProductService productService, PosDbContext db)
    {
        _productService = productService;
        _db = db;
    }

    private void PopulateCategories()
    {
        ViewBag.Categories = new SelectList(_db.Categories.OrderBy(category => category.C_Name), "C_Id", "C_Name");
    }
    // GET: /ProductService/Index
    [HttpGet]
    public IActionResult Index()
    {
        var products = _db.Products.Include(product => product.C_IdNavigation).ToList();
        return View(products);
    }

    // GET: /ProductService/Details/{id}
    [HttpGet]
    public IActionResult Details(int id)
    {
        var product = _productService.searchProduct(id);
        if (product == null)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
        product = _db.Products.Include(item => item.C_IdNavigation).FirstOrDefault(item => item.P_Id == id)!;
        return View(product);
    }

    [HttpGet]
    public IActionResult Create()
    {
        PopulateCategories();
        return View();
    }

    // POST: /ProductService/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Product p)
    {
        if (!ModelState.IsValid)
        {
            PopulateCategories();
            return View(p);
        }

        try
        {
            _productService.addProduct(p);
            TempData["SuccessMessage"] = "Product created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            PopulateCategories();
            return View(p);
        }
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var product = _productService.searchProduct(id);
        if (product == null)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
        PopulateCategories();
        return View(product);
    }

    // POST: /ProductService/Edit/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Product p)
    {
        if (id != p.P_Id)
        {
            ModelState.AddModelError(string.Empty, "The requested product does not match the submitted product.");
            p.P_Id = id;
            PopulateCategories();
            return View(p);
        }

        if (!ModelState.IsValid)
        {
            PopulateCategories();
            return View(p);
        }

        try
        {
            _productService.updateProduct(id, p);
            TempData["SuccessMessage"] = "Product updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            PopulateCategories();
            return View(p);
        }
    }

    // POST: /ProductService/Delete/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        try
        {
            _productService.deleteProduct(id);
            TempData["SuccessMessage"] = "Product deleted successfully.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    // GET: /ProductService/GetProductsByCategory/{id}
    [HttpGet]
    public IActionResult GetProductsByCategory(int categoryId)
    {
        var products = _db.Products
            .Include(product => product.C_IdNavigation)
            .Where(product => product.C_Id == categoryId)
            .ToList();
        return View("GetProductsByCategory", products);
    }
}
