using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using project.Models;
using project.Data;
using project.Services.Interface;


namespace project.Controllers;

public class StockTransferServiceController : Controller
{
    private readonly PosDbContext db;
    private readonly IStockTransferService _stockTransferService;

    public StockTransferServiceController(PosDbContext db, IStockTransferService stockTransferService)
    {
        this.db = db;
        _stockTransferService = stockTransferService;
    }

    private void PopulateCreateOptions(int? selectedPurchaseId = null, int? selectedBranchId = null)
    {
        var purchases = db.Purchases
            .Include(purchase => purchase.S_IdNavigation)
            .OrderByDescending(purchase => purchase.P_Date)
            .ToList()
            .Select(purchase => new
            {
                purchase.P_Id,
                DisplayName = $"Purchase #{purchase.P_Id} - {purchase.S_IdNavigation.S_Name}"
            })
            .ToList();

        ViewBag.SourcePurchases = new SelectList(purchases, "P_Id", "DisplayName", selectedPurchaseId);
        ViewBag.Branches = new SelectList(db.Branches.OrderBy(branch => branch.B_Name), "B_Id", "B_Name", selectedBranchId);
    }

    private void PopulateDisplayNames()
    {
        ViewBag.BranchNames = db.Branches.ToDictionary(branch => branch.B_Id, branch => branch.B_Name);
        ViewBag.PurchaseNames = db.Purchases
            .Include(purchase => purchase.S_IdNavigation)
            .ToDictionary(purchase => purchase.P_Id, purchase => $"Purchase #{purchase.P_Id} - {purchase.S_IdNavigation.S_Name}");
    }

    [HttpGet("/StockTransferService/CreateStockTransfer")]
    public IActionResult CreateStockTransfer()
    {
        PopulateCreateOptions();
        return View(new Stock_Tran { Trans_Date = DateOnly.FromDateTime(DateTime.Today), Status = "Pending" });
    }

    // Post: /StockTransferService/CreateStockTransfer
    [HttpPost("/StockTransferService/CreateStockTransfer")]
    [ValidateAntiForgeryToken]
    public IActionResult CreateStockTransfer(Stock_Tran transfer)
    {
        if (!ModelState.IsValid)
        {
            PopulateCreateOptions(transfer.From_B_Id, transfer.To_B_Id);
            return View(transfer);
        }

        try
        {
            _stockTransferService.CreateStockTransfer(transfer);
            TempData["SuccessMessage"] = "Stock transfer created.";
            return RedirectToAction(nameof(GetAllStockTransfers));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            PopulateCreateOptions(transfer.From_B_Id, transfer.To_B_Id);
            return View(transfer);
        }
    }

    // Get: /StockTransferService/GetAllStockTransfers
    [HttpGet("/StockTransferService/GetAllStockTransfers")]
    public IActionResult GetAllStockTransfers()
    {
        var transfers = _stockTransferService.GetAllStockTransfers();
        PopulateDisplayNames();
        PopulateCreateOptions();
        return View(transfers);
    }

    // Get: /StockTransferService/GetStockTransferById
    [HttpGet("/StockTransferService/GetStockTransferById")]
    public IActionResult GetStockTransferById(int transferId)
    {
        var transfer = _stockTransferService.GetStockTransferById(transferId);
        if (transfer == null)
        {
            TempData["ErrorMessage"] = "Stock transfer was not found.";
            return RedirectToAction(nameof(GetAllStockTransfers));
        }
        PopulateDisplayNames();
        return View("GetStockTransferById", transfer);
    }

    // Get: /StockTransferService/GetStockTransfersBySourceBranchId
    [HttpGet("/StockTransferService/GetStockTransfersBySourceBranchId")]
    public IActionResult GetStockTransfersBySourceBranchId(int sourceBranchId)
    {
        var transfers = _stockTransferService.GetStockTransfersBySourceBranchId(sourceBranchId);
        PopulateDisplayNames();
        PopulateCreateOptions(sourceBranchId);
        return View("GetStockTransfersBySourceBranchId", transfers);
    }

    // Get: /StockTransferService/GetStockTransfersByDestinationBranchId
    [HttpGet("/StockTransferService/GetStockTransfersByDestinationBranchId")]
    public IActionResult GetStockTransfersByDestinationBranchId(int destinationBranchId)
    {
        var transfers = _stockTransferService.GetStockTransfersByDestinationBranchId(destinationBranchId);
        PopulateDisplayNames();
        PopulateCreateOptions(selectedBranchId: destinationBranchId);
        return View("GetStockTransfersByDestinationBranchId", transfers);
    }
    
    // Post: /StockTransferService/CancelStockTransfer
    [HttpPost("/StockTransferService/CancelStockTransfer")]
    [ValidateAntiForgeryToken]
    public IActionResult CancelStockTransfer(int transferId)
    {
        try
        {
            _stockTransferService.CancelStockTransfer(transferId);
            TempData["SuccessMessage"] = "Stock transfer cancelled.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(GetAllStockTransfers));
    }
    
    // Post: /StockTransferService/ApproveStockTransfer
    [HttpPost("/StockTransferService/ApproveStockTransfer")]
    [ValidateAntiForgeryToken]
    public IActionResult ApproveStockTransfer(int transferId)
    {
        try
        {
            _stockTransferService.ApproveStockTransfer(transferId);
            TempData["SuccessMessage"] = "Stock transfer approved.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(GetAllStockTransfers));
    }

    
}
