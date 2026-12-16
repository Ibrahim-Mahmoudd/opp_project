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
    private readonly ILogger<PurchaseServiceController> _logger;

    public PurchaseServiceController(
        IPurchaseServices purchaseServices,
        PosDbContext db,
        ILogger<PurchaseServiceController> logger)
    {
        this.purchaseServices = purchaseServices;
        _db = db;
        _logger = logger;
    }

    private void PopulateSuppliers(int? selectedSupplierId = null, int? selectedBranchId = null)
    {
        ViewBag.Suppliers = new SelectList(_db.Suppliers.OrderBy(supplier => supplier.S_Name), "S_Id", "S_Name", selectedSupplierId);
        ViewBag.Branches = new SelectList(_db.Branches.OrderBy(branch => branch.B_Name), "B_Id", "B_Name", selectedBranchId);
        ViewBag.Products = _db.Products.OrderBy(product => product.P_Name).ToList();
    }

    [HttpGet]
    public IActionResult CreatePurchase()
    {
        PopulateSuppliers();
        return View(new Purchase
        {
            P_Date = DateOnly.FromDateTime(DateTime.Today),
            Status = "Open",
            Purchase_Details = new List<Purchase_Detail> { new() }
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreatePurchase(Purchase purchase)
    {
        RemoveEmptyPurchaseDetails(purchase);
        if (purchase.Purchase_Details.Count == 0)
        {
            ModelState.AddModelError(nameof(purchase.Purchase_Details), "Add at least one valid product with a quantity greater than zero.");
        }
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
            TempData["SuccessMessage"] = "Purchase and items created successfully.";
            return RedirectToAction(nameof(GetPurchaseById), new { id = purchase.P_Id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create a purchase.");
            ModelState.AddModelError(string.Empty, ex.Message);
            PopulateSuppliers(purchase.S_Id, purchase.B_Id);
            return View(purchase);
        }
    }

    private void RemoveEmptyPurchaseDetails(Purchase purchase)
    {
        var submittedDetails = purchase.Purchase_Details?.ToList() ?? new List<Purchase_Detail>();
        var validDetails = new List<Purchase_Detail>();
        for (var index = 0; index < submittedDetails.Count; index++)
        {
            var detail = submittedDetails[index];
            if (detail.Product_P_Id > 0 && detail.Quantity > 0m)
            {
                validDetails.Add(detail);
                continue;
            }

            var prefix = $"Purchase_Details[{index}]";
            foreach (var key in ModelState.Keys
                         .Where(key => key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                         .ToList())
            {
                ModelState.Remove(key);
            }
        }

        purchase.Purchase_Details = validDetails;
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
    public IActionResult GetAllPurchases(int? supplierId, int? branchId)
    {
        try
        {
            ViewBag.FilterSuppliers = new SelectList(
                _db.Suppliers.OrderBy(supplier => supplier.S_Name),
                "S_Id",
                "S_Name",
                supplierId);
            ViewBag.FilterBranches = new SelectList(
                _db.Branches.OrderBy(branch => branch.B_Name),
                "B_Id",
                "B_Name",
                branchId);
            var query = _db.Purchases
                .Include(purchase => purchase.S_IdNavigation)
                .Include(purchase => purchase.B_IdNavigation)
                .AsQueryable();
            if (supplierId.HasValue)
            {
                query = query.Where(purchase => purchase.S_Id == supplierId.Value);
            }
            if (branchId.HasValue)
            {
                query = query.Where(purchase => purchase.B_Id == branchId.Value);
            }
            var purchases = query.OrderByDescending(purchase => purchase.P_Date).ToList();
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