using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using project.Services.Interface;

namespace project.Controllers;

public class PurchaseServiceController : Controller
{
    private readonly IPurchaseServices purchaseServices;
    private readonly PosDbContext _db;

    public PurchaseServiceController(IPurchaseServices purchaseServices, PosDbContext db)
    {
        this.purchaseServices = purchaseServices;
        _db = db;
    }

    private void PopulateSuppliers(int? selectedSupplierId = null, int? selectedBranchId = null)
    {
        ViewBag.Suppliers = new SelectList(_db.Suppliers.OrderBy(supplier => supplier.S_Name), "S_Id", "S_Name", selectedSupplierId);
        ViewBag.Branches = new SelectList(_db.Branches.OrderBy(branch => branch.B_Name), "B_Id", "B_Name", selectedBranchId);
    }

    [HttpGet]
    public IActionResult CreatePurchase()
    {
        PopulateSuppliers();
        return View(new Purchase { P_Date = DateOnly.FromDateTime(DateTime.Today), Status = "Open" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreatePurchase(Purchase purchase)
    {
        if (!purchase.B_Id.HasValue)
        {
            ModelState.AddModelError(nameof(purchase.B_Id), "Please select a branch.");
        }
        if (!ModelState.IsValid)
        {
            PopulateSuppliers(purchase.S_Id, purchase.B_Id);
            return View(purchase);
        }
        try
        {
            purchaseServices.CreatePurchase(purchase);
            TempData["SuccessMessage"] = "Purchase created successfully.";
            return RedirectToAction(nameof(GetAllPurchases));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            PopulateSuppliers(purchase.S_Id, purchase.B_Id);
            return View(purchase);
        }
    }

    [HttpPost("/PurchaseService/items")]
    [ValidateAntiForgeryToken]
    public IActionResult AddPurchaseItem(Purchase_Detail detail)
    {
        try
        {
            purchaseServices.AddPurchaseItem(detail);
            TempData["SuccessMessage"] = "Purchase item saved.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(GetPurchaseById), new { id = detail.Purchase_P_Id });
    }

    [HttpPost("/PurchaseService/{purchaseId:int}/items/{detailId:int}/remove")]
    [ValidateAntiForgeryToken]
    public IActionResult RemovePurchaseItem(int purchaseId, int detailId)
    {
        try
        {
            purchaseServices.RemovePurchaseItem(purchaseId, detailId);
            TempData["SuccessMessage"] = "Purchase item removed.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(GetPurchaseById), new { id = purchaseId });
    }

    [HttpGet("/PurchaseService/{purchaseId:int}/calculate-total")]
    public IActionResult CalculateTotal(int purchaseId)
    {
        try
        {
            var total = purchaseServices.CalculateTotal(purchaseId);
            ViewBag.Total = total;
            ViewBag.PurchaseId = purchaseId;
            return View("~/Views/PurchaseService/CalculateTotal.cshtml");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(GetAllPurchases));
        }
    }

    [HttpPost("/PurchaseService/{purchaseId:int}/complete")]
    [ValidateAntiForgeryToken]
    public IActionResult CompletePurchase(int purchaseId)
    {
        try
        {
            purchaseServices.CompletePurchase(purchaseId);
            TempData["SuccessMessage"] = "Purchase completed.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(GetPurchaseById), new { id = purchaseId });
    }

    [HttpPost("/PurchaseService/{purchaseId:int}/cancel")]
    [ValidateAntiForgeryToken]
    public IActionResult CancelPurchase(int purchaseId)
    {
        try
        {
            purchaseServices.CancelPurchase(purchaseId);
            TempData["SuccessMessage"] = "Purchase cancelled.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(GetPurchaseById), new { id = purchaseId });
    }

    [HttpGet("/PurchaseService/{id:int}")]
    public IActionResult GetPurchaseById(int id)
    {
        try
        {
            var purchase = _db.Purchases
                .Include(item => item.S_IdNavigation)
                .Include(item => item.B_IdNavigation)
                .FirstOrDefault(item => item.P_Id == id) ?? purchaseServices.GetPurchaseById(id);
            ViewBag.Items = _db.Purchase_Details
                .Include(item => item.Product_P)
                .Where(item => item.Purchase_P_Id == id)
                .ToList();
            ViewBag.Products = _db.Products.ToList();
            return View("GetPurchaseById", purchase);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(GetAllPurchases));
        }
    }

    [HttpGet]
    public IActionResult GetAllPurchases()
    {
        try
        {
            var purchases = _db.Purchases
                .Include(purchase => purchase.S_IdNavigation)
                .Include(purchase => purchase.B_IdNavigation)
                .ToList();
            return View(purchases);
        }
        catch (Exception ex)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
    }

    [HttpGet("/PurchaseService/supplier/{supplierId:int}")]
    public IActionResult GetPurchasesBySupplier(int supplierId)
    {
        try
        {
            var purchases = _db.Purchases
                .Include(purchase => purchase.S_IdNavigation)
                .Include(purchase => purchase.B_IdNavigation)
                .Where(purchase => purchase.S_Id == supplierId)
                .ToList();
            return View("GetPurchasesBySupplier", purchases);
        }
        catch (Exception ex)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
    }

    [HttpGet("/PurchaseService/branch/{branchId:int}")]
    public IActionResult GetPurchasesByBranch(int branchId)
    {
        try
        {
            var purchases = _db.Purchases
                .Include(purchase => purchase.S_IdNavigation)
                .Include(purchase => purchase.B_IdNavigation)
                .Where(purchase => purchase.B_Id == branchId)
                .ToList();
            return View("GetPurchasesByBranch", purchases);
        }
        catch (Exception ex)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
    }
}