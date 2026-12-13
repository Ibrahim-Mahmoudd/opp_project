using Microsoft.AspNetCore.Mvc;
using project.Models;
using project.Services.Interface;
namespace project.Controllers;
public class StockTransfersController : Controller
{
    private readonly IStockTransferService service;
    public StockTransfersController(IStockTransferService service)=>this.service=service;
    public IActionResult Index()=>View(service.GetAllStockTransfers());
    public IActionResult Details(int id){var transfer=service.GetStockTransferById(id);return transfer==null?NotFound():View(transfer);}
    [HttpGet] public IActionResult Create()=>View();
    [HttpPost,ValidateAntiForgeryToken] public IActionResult Create(Stock_Tran model)
    {
        if(!ModelState.IsValid)return View(model);
        try{service.CreateStockTransfer(model);TempData["Success"]="Stock transfer created.";return RedirectToAction(nameof(Index));}
        catch(Exception ex){ModelState.AddModelError("",ex.Message);return View(model);}
    }
    [HttpPost,ValidateAntiForgeryToken] public IActionResult Approve(int id){try{service.ApproveStockTransfer(id);TempData["Success"]="Transfer approved.";}catch(Exception ex){TempData["Error"]=ex.Message;}return RedirectToAction(nameof(Details),new{id});}
    [HttpPost,ValidateAntiForgeryToken] public IActionResult Cancel(int id){try{service.CancelStockTransfer(id);TempData["Success"]="Transfer cancelled.";}catch(Exception ex){TempData["Error"]=ex.Message;}return RedirectToAction(nameof(Details),new{id});}
}
