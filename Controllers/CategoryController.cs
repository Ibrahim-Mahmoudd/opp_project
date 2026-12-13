using Microsoft.AspNetCore.Mvc;
using project.Models;
using project.Services.Interface;
namespace project.Controllers;
public class CategoryController : Controller
{
    private readonly ICategoryService service;
    public CategoryController(ICategoryService service) => this.service = service;
    public IActionResult Index() => View(service.GetAllCategories());
    public IActionResult Details(int id) { try { return View(service.searchCategory(id)); } catch { return NotFound(); } }
    public IActionResult Products(int id) { try { ViewBag.Category=service.searchCategory(id); return View(service.GetProductsByCategory(id)); } catch { return NotFound(); } }
    [HttpGet] public IActionResult Create() => View();
    [HttpPost, ValidateAntiForgeryToken] public IActionResult Create(Category model)
    { if (!ModelState.IsValid) return View(model); try { service.addCategory(model); TempData["Success"]="Category created."; return RedirectToAction(nameof(Index)); } catch(Exception ex) { ModelState.AddModelError("",ex.Message); return View(model); } }
    [HttpGet] public IActionResult Edit(int id) { try { return View(service.searchCategory(id)); } catch { return NotFound(); } }
    [HttpPost, ValidateAntiForgeryToken] public IActionResult Edit(int id, Category model)
    { if(id!=model.C_Id) return BadRequest(); if(!ModelState.IsValid) return View(model); try { service.updateCategory(id,model); TempData["Success"]="Category updated."; return RedirectToAction(nameof(Index)); } catch(Exception ex) { ModelState.AddModelError("",ex.Message); return View(model); } }
    [HttpPost, ValidateAntiForgeryToken] public IActionResult Delete(int id)
    { try { service.deleteCategory(id); TempData["Success"]="Category deleted."; } catch(Exception ex) { TempData["Error"]=ex.Message; } return RedirectToAction(nameof(Index)); }
}