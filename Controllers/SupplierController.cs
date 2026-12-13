using Microsoft.AspNetCore.Mvc;
using project.Models;
using project.Services.Interface;
namespace project.Controllers;
public class SupplierController : Controller
{
    private readonly ISupplierService service;
    public SupplierController(ISupplierService service) => this.service=service;
    public IActionResult Index() => View(service.GetAllSuppliers());
    public IActionResult Details(int id) { try { return View(service.SearchSupplierById(id)); } catch { return NotFound(); } }
    public IActionResult Purchases(int id) { try { ViewBag.Supplier=service.SearchSupplierById(id); return View(service.GetSupplierPurchases(id)); } catch { return NotFound(); } }
    [HttpGet] public IActionResult Create() => View();
    [HttpPost, ValidateAntiForgeryToken] public IActionResult Create(Supplier model)
    { if(!ModelState.IsValid)return View(model); try { service.AddSupplier(model); TempData["Success"]="Supplier created."; return RedirectToAction(nameof(Index)); } catch(Exception ex) { ModelState.AddModelError("",ex.Message); return View(model); } }
    [HttpGet] public IActionResult Edit(int id) { try { return View(service.SearchSupplierById(id)); } catch { return NotFound(); } }
    [HttpPost, ValidateAntiForgeryToken] public IActionResult Edit(int id, Supplier model)
    { if(id!=model.S_Id)return BadRequest(); if(!ModelState.IsValid)return View(model); try { service.UpdateSupplier(id,model); TempData["Success"]="Supplier updated."; return RedirectToAction(nameof(Index)); } catch(Exception ex) { ModelState.AddModelError("",ex.Message); return View(model); } }
    [HttpPost, ValidateAntiForgeryToken] public IActionResult Delete(int id)
    { try { service.DeleteSupplier(id); TempData["Success"]="Supplier deleted."; } catch(Exception ex) { TempData["Error"]=ex.Message; } return RedirectToAction(nameof(Index)); }
}