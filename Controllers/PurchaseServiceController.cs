using Microsoft.AspNetCore.Mvc;
using project.Models;
using project.Services.Interface;

namespace project.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PurchasesController : ControllerBase
{
    private readonly IPurchaseServices purchaseServices;

    public PurchasesController(IPurchaseServices purchaseServices)
    {
        this.purchaseServices = purchaseServices;
    }

    [HttpPost]
    public IActionResult CreatePurchase([FromBody] Purchase purchase)
    {
        try
        {
            var created = purchaseServices.CreatePurchase(purchase);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("items")]
    public IActionResult AddPurchaseItem([FromBody] Purchase_Detail detail)
    {
        try
        {
            purchaseServices.AddPurchaseItem(detail);
            return Ok("Purchase item added successfully.");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{purchaseId}/items/{detailId}")]
    public IActionResult RemovePurchaseItem(int purchaseId, int detailId)
    {
        try
        {
            purchaseServices.RemovePurchaseItem(purchaseId, detailId);
            return Ok("Purchase item removed successfully.");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{purchaseId}/calculate-total")]
    public IActionResult CalculateTotal(int purchaseId)
    {
        try
        {
            var total = purchaseServices.CalculateTotal(purchaseId);
            return Ok(total);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{purchaseId}/complete")]
    public IActionResult CompletePurchase(int purchaseId)
    {
        try
        {
            purchaseServices.CompletePurchase(purchaseId);
            return Ok("Purchase completed successfully.");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{purchaseId}/cancel")]
    public IActionResult CancelPurchase(int purchaseId)
    {
        try
        {
            purchaseServices.CancelPurchase(purchaseId);
            return Ok("Purchase cancelled successfully.");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id}")]
    public IActionResult GetPurchaseById(int id)
    {
        try
        {
            var purchase = purchaseServices.GetPurchaseById(id);
            return Ok(purchase);
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpGet]
    public IActionResult GetAllPurchases()
    {
        try
        {
            var purchases = purchaseServices.GetAllPurchases();
            return Ok(purchases);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("supplier/{supplierId}")]
    public IActionResult GetPurchasesBySupplier(int supplierId)
    {
        try
        {
            var purchases = purchaseServices.GetPurchasesBySupplier(supplierId);
            return Ok(purchases);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("branch/{branchId}")]
    public IActionResult GetPurchasesByBranch(int branchId)
    {
        try
        {
            var purchases = purchaseServices.GetPurchasesByBranch(branchId);
            return Ok(purchases);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}