using Microsoft.AspNetCore.Mvc;
using project.Models;
using project.Services.Interface;
namespace project.Controllers;
public class CustomerController : Controller
{
    private readonly ICustomerService service;
    public CustomerController(ICustomerService service) => this.service = service;
    public IActionResult Index() => View(service.viewAllCustomers());
    public IActionResult Details(int id) { try { return View(service.searchCustomer(id)); } catch { return NotFound(); } }
    public IActionResult Sales(int id) { try { ViewBag.Customer=service.searchCustomer(id); return View(service.getcustomersales(id)); } catch { return NotFound(); } }
    [HttpGet] public IActionResult Create() => View();
    [HttpPost, ValidateAntiForgeryToken] public IActionResult Create(Customer model)
    { if(!ModelState.IsValid) return View(model); try { service.addCustomer(model); TempData["Success"]="Customer created."; return RedirectToAction(nameof(Index)); } catch(Exception ex) { ModelState.AddModelError("",ex.Message); return View(model); } }
    [HttpGet] public IActionResult Edit(int id) { try { return View(service.searchCustomer(id)); } catch { return NotFound(); } }
    [HttpPost, ValidateAntiForgeryToken] public IActionResult Edit(int id, Customer model)
    { if(id!=model.C_Id) return BadRequest(); if(!ModelState.IsValid) return View(model); try { service.updateCustomer(id,model); TempData["Success"]="Customer updated."; return RedirectToAction(nameof(Index)); } catch(Exception ex) { ModelState.AddModelError("",ex.Message); return View(model); } }
    [HttpPost, ValidateAntiForgeryToken] public IActionResult Delete(int id)
    { try { service.deleteCustomer(id); TempData["Success"]="Customer deleted."; } catch(Exception ex) { TempData["Error"]=ex.Message; } return RedirectToAction(nameof(Index)); }
}