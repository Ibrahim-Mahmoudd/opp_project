using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using project.Services.Interface;

namespace project.Controllers;

public class PurchasesController : Controller
{
    private readonly IPurchaseServices service;
    private readonly PosDbContext db;
    public PurchasesController(IPurchaseServices service, PosDbContext db) { this.service=service; this.db=db; }

    [HttpGet]
    public IActionResult Index() => View(service.GetAllPurchases());

    [HttpGet]
    public IActionResult Details(int id)
    {
        try
        {
            var purchase=service.GetPurchaseById(id);
            ViewBag.Items=db.Purchase_Details.Include(x=>x.Product_P).Where(x=>x.Purchase_P_Id==id).AsNoTracking().ToList();
            return View(purchase);
        }
        catch { return NotFound(); }
    }

    [HttpGet]
    public IActionResult Create() { LoadSuppliers(); return View(); }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(Purchase model)
    {
        if(!ModelState.IsValid) { LoadSuppliers(); return View(model); }
        try { service.CreatePurchase(model); TempData["Success"]="Purchase created."; return RedirectToAction(nameof(Details),new{id=model.P_Id}); }
        catch(Exception ex) { ModelState.AddModelError("",ex.Message); LoadSuppliers(); return View(model); }
    }

    [HttpGet]
    public IActionResult AddItem(int purchaseId) { ViewBag.PurchaseId=purchaseId; LoadProducts(); return View(new Purchase_Detail{Purchase_P_Id=purchaseId}); }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult AddItem(Purchase_Detail model)
    {
        if(!ModelState.IsValid) { ViewBag.PurchaseId=model.Purchase_P_Id; LoadProducts(); return View(model); }
        try { service.AddPurchaseItem(model); TempData["Success"]="Item added."; return RedirectToAction(nameof(Details),new{id=model.Purchase_P_Id}); }
        catch(Exception ex) { ModelState.AddModelError("",ex.Message); ViewBag.PurchaseId=model.Purchase_P_Id; LoadProducts(); return View(model); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult RemoveItem(int purchaseId,int detailId)
    {
        try { service.RemovePurchaseItem(purchaseId,detailId); TempData["Success"]="Item removed."; }
        catch(Exception ex) { TempData["Error"]=ex.Message; }
        return RedirectToAction(nameof(Details),new{id=purchaseId});
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Complete(int id)
    {
        try { service.CompletePurchase(id); TempData["Success"]="Purchase completed."; }
        catch(Exception ex) { TempData["Error"]=ex.Message; }
        return RedirectToAction(nameof(Details),new{id});
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Cancel(int id)
    {
        try { service.CancelPurchase(id); TempData["Success"]="Purchase cancelled."; }
        catch(Exception ex) { TempData["Error"]=ex.Message; }
        return RedirectToAction(nameof(Details),new{id});
    }

    private void LoadSuppliers() => ViewBag.Suppliers=new SelectList(db.Suppliers.AsNoTracking().ToList(),"S_Id","S_Name");
    private void LoadProducts() => ViewBag.Products=new SelectList(db.Products.AsNoTracking().ToList(),"P_Id","P_Name");
}
