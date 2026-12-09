using project.Models;
using project.Data;
using project.Services.Interface;
using project.Services.Implementation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
namespace project.Controllers;

public class SupplierService : Controller
{
    private readonly PosDbContext db;
    private readonly ISupplierService _supplierService;
    public SupplierService(PosDbContext db, ISupplierService supplierService)
    {
        this.db = db;
        this._supplierService = supplierService;
    }
    public IActionResult AddSupplier(Supplier s)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            _supplierService.AddSupplier(s);
            return Ok(new { message = "Supplier created successfully.", data = s });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    public IActionResult GetAllSuppliers()
    {
        try
        {
            var suppliers = _supplierService.GetAllSuppliers();
            return Ok(suppliers);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    public IActionResult SearchSupplierById(int id)
    {
        try
        {
            var supplier = _supplierService.SearchSupplierById(id);
            return Ok(supplier);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    public IActionResult UpdateSupplier(int id, Supplier s)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            _supplierService.UpdateSupplier(id, s);
            return Ok(new { message = "Supplier updated successfully.", data = s });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    public IActionResult DeleteSupplier(int id)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            _supplierService.DeleteSupplier(id);
            return Ok(new { message = "Supplier deleted successfully." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    public IActionResult GetSupplierPurchases(int supplierId)
    {
        try
        {
            var purchases = _supplierService.GetSupplierPurchases(supplierId);
            return Ok(purchases);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
