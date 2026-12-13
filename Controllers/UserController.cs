using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using project.Services.Interface;
namespace project.Controllers;
public class UserController : Controller
{
    private readonly IUserService service; private readonly PosDbContext db;
    public UserController(IUserService service, PosDbContext db) { this.service=service; this.db=db; }
    public IActionResult Index() => View(service.GetAllUsers());
    public IActionResult Details(int id) { var user=service.searchUser(id); return user==null ? NotFound() : View(user); }
    [HttpGet] public IActionResult Create() { LoadLists(); return View(); }
    [HttpPost, ValidateAntiForgeryToken] public IActionResult Create(User model)
    {
        if(!ModelState.IsValid) { LoadLists(); return View(model); }
        try { service.addUser(model); TempData["Success"]="User created."; return RedirectToAction(nameof(Index)); }
        catch(Exception ex) { ModelState.AddModelError("",ex.Message); LoadLists(); return View(model); }
    }
    [HttpGet] public IActionResult Edit(int id) { var user=service.searchUser(id); if(user==null)return NotFound(); LoadLists(); return View(user); }
    [HttpPost, ValidateAntiForgeryToken] public IActionResult Edit(int id, User model)
    {
        if(id!=model.User_Id)return BadRequest();
        if(!ModelState.IsValid){LoadLists();return View(model);}
        try{service.updateUser(id,model);TempData["Success"]="User updated.";return RedirectToAction(nameof(Index));}
        catch(Exception ex){ModelState.AddModelError("",ex.Message);LoadLists();return View(model);}
    }
    [HttpPost, ValidateAntiForgeryToken] public IActionResult Delete(int id)
    {
        try{service.deleteUser(id);TempData["Success"]="User deleted.";}
        catch(Exception ex){TempData["Error"]=ex.Message;}
        return RedirectToAction(nameof(Index));
    }
    private void LoadLists()
    {
        ViewBag.Roles=new SelectList(db.Roles.AsNoTracking().ToList(),"R_Id","R_Name");
        ViewBag.Branches=new SelectList(db.Branches.AsNoTracking().ToList(),"B_Id","B_Name");
    }
}
