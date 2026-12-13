using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using project.Services.Interface;

namespace project.Controllers;

public class SalesController : Controller
{
    private readonly ISalesService service; private readonly PosDbContext db;
    public SalesController(ISalesService service, PosDbContext db) { this.service=service; this.db=db; }

    public IActionResult Index() => View(service.GetAllSales());

    public IActionResult Details(int id)
    {
        try { var sale=service.GetSaleById(id); ViewBag.Items=db.Sale_Details.Include(x=>x.P_IdNavigation).Where(x=>x.S_Id==id).AsNoTracking().ToList(); return View(sale); }
        catch { return NotFound(); }
    }

    [HttpGet] public IActionResult Create() { LoadLists(); return View(); }
    [HttpPost, ValidateAntiForgeryToken] public IActionResult Create(Sale model)
    {
        if(!ModelState.IsValid) { LoadLists(); return View(model); }
        try { service.createsales(model); TempData["Success"]="Sale created."; return RedirectToAction(nameof(Details),new{id=model.S_Id}); }
        catch(Exception ex) { ModelState.AddModelError("",ex.Message); LoadLists(); return View(model); }
    }

    [HttpGet] public IActionResult AddItem(int saleId) { LoadProducts(); return View(new Sale_Detail{S_Id=saleId}); }
    [HttpPost, ValidateAntiForgeryToken] public IActionResult AddItem(Sale_Detail model)
    {
        if(!ModelState.IsValid) { LoadProducts(); return View(model); }
        try { service.AddSaleItem(model); service.CalculateLineItemTotal(model.SD_Id); service.calculateTotal(model.S_Id); TempData["Success"]="Sale item added."; return RedirectToAction(nameof(Details),new{id=model.S_Id}); }
        catch(Exception ex) { ModelState.AddModelError("",ex.Message); LoadProducts(); return View(model); }
    }

    [HttpPost, ValidateAntiForgeryToken] public IActionResult RemoveItem(int saleId,int detailId)
    {
        try { service.RemoveSaleItem(detailId); service.calculateTotal(saleId); TempData["Success"]="Item removed."; }
        catch(Exception ex) { TempData["Error"]=ex.Message; }
        return RedirectToAction(nameof(Details),new{id=saleId});
    }

    [HttpPost, ValidateAntiForgeryToken] public IActionResult Complete(int id) { try { service.completeSale(id); TempData["Success"]="Sale completed."; } catch(Exception ex){TempData["Error"]=ex.Message;} return RedirectToAction(nameof(Details),new{id}); }
    [HttpPost, ValidateAntiForgeryToken] public IActionResult Cancel(int id) { try { service.cancelSale(id); TempData["Success"]="Sale cancelled."; } catch(Exception ex){TempData["Error"]=ex.Message;} return RedirectToAction(nameof(Details),new{id}); }

    private void LoadLists()
    {
        ViewBag.Customers=new SelectList(db.Customers.AsNoTracking().ToList(),"C_Id","Name");
        ViewBag.Branches=new SelectList(db.Branches.AsNoTracking().ToList(),"B_Id","B_Name");
        ViewBag.Users=new SelectList(db.Users.AsNoTracking().Select(u=>new{u.User_Id,Name=u.F_Name+" "+u.L_Name}).ToList(),"User_Id","Name");
    }
    private void LoadProducts() => ViewBag.Products=new SelectList(db.Products.AsNoTracking().ToList(),"P_Id","P_Name");
}
