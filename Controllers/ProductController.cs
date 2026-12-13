using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using project.Services.Interface;
namespace project.Controllers;
public class ProductController : Controller
{
    private readonly IProductService service; private readonly PosDbContext db;
    public ProductController(IProductService service, PosDbContext db) { this.service=service; this.db=db; }
    public IActionResult Index() => View(service.viewAllProducts());
    public IActionResult Details(int id) { try { return View(service.searchProduct(id)); } catch { return NotFound(); } }
    [HttpGet] public IActionResult Create() { LoadCategories(); return View(); }
    [HttpPost, ValidateAntiForgeryToken] public IActionResult Create(Product model)
    {
        if(!ModelState.IsValid) { LoadCategories(); return View(model); }
        try { service.addProduct(model); TempData["Success"]="Product created."; return RedirectToAction(nameof(Index)); }
        catch(Exception ex) { ModelState.AddModelError("",ex.Message); LoadCategories(); return View(model); }
    }
    [HttpGet] public IActionResult Edit(int id) { try { var p=service.searchProduct(id); LoadCategories(); return View(p); } catch { return NotFound(); } }
    [HttpPost, ValidateAntiForgeryToken] public IActionResult Edit(int id, Product model)
    {
        if(id!=model.P_Id) return BadRequest();
        if(!ModelState.IsValid) { LoadCategories(); return View(model); }
        try { service.updateProduct(id,model); TempData["Success"]="Product updated."; return RedirectToAction(nameof(Index)); }
        catch(Exception ex) { ModelState.AddModelError("",ex.Message); LoadCategories(); return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken] public IActionResult Delete(int id)
    {
        try { service.deleteProduct(id); TempData["Success"]="Product deleted."; }
        catch(Exception ex) { TempData["Error"]=ex.Message; }
        return RedirectToAction(nameof(Index));
    }
    private void LoadCategories() => ViewBag.Categories=new SelectList(db.Categories.AsNoTracking().ToList(),"C_Id","C_Name");
}
