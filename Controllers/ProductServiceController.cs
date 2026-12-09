using Microsoft.AspNetCore.Mvc;
using project.Models;   
using project.Services.Interface;
namespace project.Controllers;

public class ProductServiceController : Controller
{
    private readonly IProductService _productService;
    public ProductServiceController(IProductService productService)
    {
        _productService = productService;
    }
    // GET: /ProductService/Index
    [HttpGet]
    public IActionResult Index()    
    {
        var products = _productService.viewAllProducts();
        return Ok(products);
    }

    // GET: /ProductService/Details/{id}
    [HttpGet]
    public IActionResult Details(int id)
    {
        var product = _productService.searchProduct(id);
        if (product == null)
        {
            return NotFound(new { message = "Product not found." });
        }
        return Ok(product);
    }

    // POST: /ProductService/Create
    [HttpPost]
    public IActionResult Create(Product p)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        _productService.addProduct(p);
        return Ok(p);
    }

    // POST: /ProductService/Edit/{id}
    [HttpPost]
    public IActionResult Edit(int id, Product p)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        _productService.updateProduct(id, p);
        return Ok(p);
    }

    // DELETE: /ProductService/Delete/{id}
    [HttpDelete]
    public IActionResult Delete(int id)
    {
        _productService.deleteProduct(id);
        return Ok(new { message = "Product deleted successfully." });
    }

    // GET: /ProductService/GetProductsByCategory/{id}
    [HttpGet]
    public IActionResult GetProductsByCategory(int categoryId)
    {
        var products = _productService.GetProductsByCategory(categoryId);
        return Ok(products);
    }
}
