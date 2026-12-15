using project.Models;
using project.Data;
using project.Services.Interface;
using project.Services.Implementation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
namespace project.Controllers;

public class SupplierServiceController : Controller
{
    private readonly PosDbContext db;
    private readonly ISupplierService _supplierService;
    public SupplierServiceController(PosDbContext db, ISupplierService supplierService)
    {
        this.db = db;
        this._supplierService = supplierService;
    }
    [HttpGet]
    public IActionResult AddSupplier()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddSupplier(Supplier s)
    {
        if (!ModelState.IsValid)
        {
            return View(s);
        }
        try
        {
            _supplierService.AddSupplier(s);
            TempData["SuccessMessage"] = "Supplier created successfully.";
            return RedirectToAction(nameof(GetAllSuppliers));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(s);
        }
    }
    [HttpGet]
    public IActionResult GetAllSuppliers()
    {
        try
        {
            var suppliers = _supplierService.GetAllSuppliers();
            return View(suppliers);
        }
        catch (Exception ex)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
    }
    [HttpGet]
    public IActionResult SearchSupplierById(int id)
    {
        try
        {
            var supplier = _supplierService.SearchSupplierById(id);
            return View("SearchSupplierById", supplier);
        }
        catch (Exception ex)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateSupplier(int id, Supplier s)
    {
        if (id != s.S_Id)
        {
            ModelState.AddModelError(string.Empty, "The supplier ID does not match the submitted supplier.");
        }
        if (!ModelState.IsValid)
        {
            return View("~/Views/SupplierService/SearchSupplierById.cshtml", s);
        }
        try
        {
            _supplierService.UpdateSupplier(id, s);
            TempData["SuccessMessage"] = "Supplier updated successfully.";
            return RedirectToAction(nameof(GetAllSuppliers));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View("~/Views/SupplierService/SearchSupplierById.cshtml", s);
        }
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteSupplier(int id)
    {
        if (!ModelState.IsValid)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
        try
        {
            _supplierService.DeleteSupplier(id);
            TempData["SuccessMessage"] = "Supplier deleted successfully.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(GetAllSuppliers));
    }
    [HttpGet]
    public IActionResult GetSupplierPurchases(int supplierId)
    {
        try
        {
            var purchases = _supplierService.GetSupplierPurchases(supplierId);
            return View("~/Views/SupplierService/GetSupplierPurchases.cshtml", purchases);
        }
        catch (Exception ex)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
    }
}
