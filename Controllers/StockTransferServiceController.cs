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
            .Where(purchase => purchase.Status == "Completed" && purchase.B_Id != null)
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
        ViewBag.Products = db.Products.OrderBy(product => product.P_Name).ToList();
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
        return View(new Stock_Tran
        {
            Trans_Date = DateOnly.FromDateTime(DateTime.Today),
            Status = "Pending",
            Trans_Details = new List<Trans_Detail> { new() }
        });
    }

    // Post: /StockTransferService/CreateStockTransfer
    [HttpPost("/StockTransferService/CreateStockTransfer")]
    [ValidateAntiForgeryToken]
    public IActionResult CreateStockTransfer(Stock_Tran transfer)
    {
        RemoveEmptyTransferDetails(transfer);
        if (transfer.Trans_Details.Count == 0)
        {
            ModelState.AddModelError(nameof(transfer.Trans_Details), "Add at least one valid product with a quantity greater than zero.");
        }
        if (!ModelState.IsValid)
        {
            EnsureTransferItemRow(transfer);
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
            EnsureTransferItemRow(transfer);
            PopulateCreateOptions(transfer.From_B_Id, transfer.To_B_Id);
            return View(transfer);
        }
    }

    private void RemoveEmptyTransferDetails(Stock_Tran transfer)
    {
        var submittedDetails = transfer.Trans_Details?.ToList() ?? new List<Trans_Detail>();
        var validDetails = new List<Trans_Detail>();
        for (var index = 0; index < submittedDetails.Count; index++)
        {
            var detail = submittedDetails[index];
            if (detail.P_Id > 0 && detail.Quantity > 0m)
            {
                validDetails.Add(detail);
                continue;
            }

            var prefix = $"Trans_Details[{index}]";
            foreach (var key in ModelState.Keys
                         .Where(key => key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                         .ToList())
            {
                ModelState.Remove(key);
            }
        }

        transfer.Trans_Details = validDetails;
    }

    private static void EnsureTransferItemRow(Stock_Tran transfer)
    {
        transfer.Trans_Details ??= new List<Trans_Detail>();
        if (transfer.Trans_Details.Count == 0)
        {
            transfer.Trans_Details.Add(new Trans_Detail());
        }
    }

    // Get: /StockTransferService/GetAllStockTransfers
    [HttpGet("/StockTransferService/GetAllStockTransfers")]
    public IActionResult GetAllStockTransfers(int? sourcePurchaseId, int? destinationBranchId)
    {
        var transfers = _stockTransferService.GetAllStockTransfers(sourcePurchaseId, destinationBranchId);
        PopulateDisplayNames();
        PopulateCreateOptions(sourcePurchaseId, destinationBranchId);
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
        ViewBag.TransferProducts = new SelectList(
            db.Purchase_Details
                .Where(detail => detail.Purchase_P_Id == transfer.From_B_Id)
                .Select(detail => new { detail.Product_P_Id, detail.Product_P.P_Name })
                .ToList(),
            "Product_P_Id",
            "P_Name");
        return View("GetStockTransferById", transfer);
    }

    [HttpPost("/StockTransferService/{transferId:int}/items")]
    [ValidateAntiForgeryToken]
    public IActionResult AddTransferItem(int transferId, int productId, decimal quantity)
    {
        try
        {
            _stockTransferService.AddTransferItem(transferId, productId, quantity);
            TempData["SuccessMessage"] = "Transfer item added.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(GetStockTransferById), new { transferId });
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
        return RedirectToAction(nameof(GetStockTransferById), new { transferId });
    }

    
}
