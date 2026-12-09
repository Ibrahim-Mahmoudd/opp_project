using Microsoft.AspNetCore.Mvc;
using project.Models;
using project.Services.Interface;
using project.Data;
namespace project.Controllers;

public class InventoryServiceController  :Controller
{
    private readonly PosDbContext db;
    private readonly IInventoryService _inventoryService;
    public InventoryServiceController(IInventoryService inventoryService , PosDbContext db)
    {
        this.db = db;
        _inventoryService = inventoryService;
    }

    // GET: /InventoryService/GetAllInventoryItems
    [HttpGet]
    public IActionResult GetAllInventoryItems()
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var inventoryItems = _inventoryService.GetAllInventoryItems();
            return Ok(inventoryItems);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        
    }

    // GET: /InventoryService/GetInventoryByBranch/{branchId}
    [HttpGet]
    public IActionResult GetInventoryByBranch(int branchId)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var inventoryItems = _inventoryService.GetInventoryByBranch(branchId);
            return Ok(inventoryItems);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // GET: /InventoryService/GetProductStock/{productId}
    [HttpGet]
    public IActionResult GetProductStock(int productId)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var productStack = _inventoryService.GetProductStock(productId);
            return Ok(productStack);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // GET: /InventoryService/GetLowStockProducts
    [HttpGet]
    public IActionResult GetLowStockProducts()
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var lowStockProducts = _inventoryService.GetLowStockProducts();
            return Ok(lowStockProducts);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    
    // GET: /InventoryService/CheckAvailability/{productId}/{branchId}
    [HttpGet]
    public IActionResult CheckAvailability(int productId, int branchId)
    {   
        var availability = _inventoryService.CheckAvailability(productId, branchId);
        return Ok(availability);
    }

    //GET: /InventoryService/GetInventoryByProduct/{productId}
    [HttpGet]
    public IActionResult GetInventoryByProduct(int productId)
    {
        var inventoryItems = _inventoryService.GetInventoryByProduct(productId);
        return Ok(inventoryItems);
    }
}
