using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using project.Services.Interface;
namespace project.Controllers;
public class InventoryTransactionsController : Controller
{
    private readonly IInventoryTransactionService service; private readonly PosDbContext db;
    public InventoryTransactionsController(IInventoryTransactionService service,PosDbContext db){this.service=service;this.db=db;}
    public IActionResult Index()=>View(service.GetAllInventoryTransactions());
    public IActionResult Details(int id){var item=service.GetInventoryTransactionById(id);return item==null?NotFound():View(item);}
    [HttpGet] public IActionResult Create(){LoadLists();return View();}
    [HttpPost,ValidateAntiForgeryToken] public IActionResult Create(Inv_Tran model)
    {
        if(!ModelState.IsValid){LoadLists();return View(model);}
        try{service.CreateInventoryTransaction(model);TempData["Success"]="Inventory transaction created.";return RedirectToAction(nameof(Index));}
        catch(Exception ex){ModelState.AddModelError("",ex.Message);LoadLists();return View(model);}
    }
    private void LoadLists()
    {
        ViewBag.Branches=new SelectList(db.Branches.AsNoTracking().ToList(),"B_Id","B_Name");
        ViewBag.Products=new SelectList(db.Products.AsNoTracking().ToList(),"P_Id","P_Name");
        ViewBag.Users=new SelectList(db.Users.AsNoTracking().Select(u=>new{u.User_Id,Name=u.F_Name+" "+u.L_Name}).ToList(),"User_Id","Name");
    }
}
