using Microsoft.AspNetCore.Mvc;
using project.Models;
using project.Services.Interface;
using project.Data;
using Microsoft.EntityFrameworkCore;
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
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
        try
        {
            var inventoryItems = _inventoryService.GetAllInventoryItems();
            return View(inventoryItems);
        }
        catch (Exception ex)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
        
    }

    // GET: /InventoryService/GetInventoryByBranch/{branchId}
    [HttpGet]
    public IActionResult GetInventoryByBranch(int branchId)
    {
        if (!ModelState.IsValid)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
        try
        {
            var inventoryItems = _inventoryService.GetInventoryByBranch(branchId);
            return View("GetInventoryByBranch", inventoryItems);
        }
        catch (Exception ex)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
    }

    // GET: /InventoryService/GetProductStock/{productId}
    [HttpGet]
    public IActionResult GetProductStock(int productId)
    {
        if (!ModelState.IsValid)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
        try
        {
            var productStack = _inventoryService.GetProductStock(productId);
            return View("GetProductStock", productStack);
        }
        catch (Exception ex)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
    }

    // GET: /InventoryService/GetLowStockProducts
    [HttpGet]
    public IActionResult GetLowStockProducts()
    {
        if (!ModelState.IsValid)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
        try
        {
            var lowStockProducts = _inventoryService.GetLowStockProducts();
            return View("GetLowStockProducts", lowStockProducts);
        }
        catch (Exception ex)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
    }
    
    // GET: /InventoryService/CheckAvailability/{productId}/{branchId}
    [HttpGet]
    public IActionResult CheckAvailability(int productId, int branchId)
    {   
        var availability = _inventoryService.CheckAvailability(productId, branchId);
        return View("CheckAvailability", availability);
    }

    //GET: /InventoryService/GetInventoryByProduct/{productId}
    [HttpGet]
    public IActionResult GetInventoryByProduct(int productId)
    {
        var inventoryItems = _inventoryService.GetInventoryByProduct(productId);
        return View("GetInventoryByProduct", inventoryItems);
    }
}
