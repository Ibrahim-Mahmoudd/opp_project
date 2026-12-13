using Microsoft.AspNetCore.Mvc;
using project.Models;
using project.Services.Interface;
namespace project.Controllers;
public class RoleController : Controller
{
    private readonly IRoleService service;
    public RoleController(IRoleService service) => this.service=service;
    public IActionResult Index() => View(service.GetAllRoles());
    public IActionResult Details(int id) { var role=service.searchRole(id); return role==null ? NotFound() : View(role); }
    public IActionResult Users(int id) { var role=service.searchRole(id); if(role==null)return NotFound(); ViewBag.Role=role; return View(service.GetUsersByRole(id)); }
    [HttpGet] public IActionResult Create() => View();
    [HttpPost, ValidateAntiForgeryToken] public IActionResult Create(Role model)
    { if(!ModelState.IsValid) return View(model); try { service.addRole(model); TempData["Success"]="Role created."; return RedirectToAction(nameof(Index)); } catch(Exception ex) { ModelState.AddModelError("",ex.Message); return View(model); } }
    [HttpGet] public IActionResult Edit(int id) { var role=service.searchRole(id); return role==null ? NotFound() : View(role); }
    [HttpPost, ValidateAntiForgeryToken] public IActionResult Edit(int id, Role model)
    { if(id!=model.R_Id)return BadRequest(); if(!ModelState.IsValid)return View(model); try { service.updateRole(id,model); TempData["Success"]="Role updated."; return RedirectToAction(nameof(Index)); } catch(Exception ex) { ModelState.AddModelError("",ex.Message); return View(model); } }
    [HttpPost, ValidateAntiForgeryToken] public IActionResult Delete(int id)
    { try { service.deleteRole(id); TempData["Success"]="Role deleted."; } catch(Exception ex) { TempData["Error"]=ex.Message; } return RedirectToAction(nameof(Index)); }
}