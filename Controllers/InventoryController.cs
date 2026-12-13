using Microsoft.AspNetCore.Mvc;
using project.Services.Interface;
namespace project.Controllers;
public class InventoryController : Controller
{
    private readonly IInventoryService service;
    public InventoryController(IInventoryService service)=>this.service=service;
    public IActionResult Index()=>View(service.GetAllInventoryItems());
    public IActionResult ByBranch(int branchId)=>View("Index",service.GetInventoryByBranch(branchId));
    public IActionResult ByProduct(int productId)=>View("Index",service.GetInventoryByProduct(productId));
    public IActionResult LowStock()=>View("Index",service.GetLowStockProducts());
}
