using Microsoft.AspNetCore.Mvc;
using project.Models;
using Microsoft.EntityFrameworkCore.SqlServer;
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

    // Post: /StockTransferService/CreateStockTransfer
    [HttpPost("/StockTransferService/CreateStockTransfer")]
    public IActionResult CreateStockTransfer(Stock_Tran transfer)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            _stockTransferService.CreateStockTransfer(transfer);
            return Ok(new { message = "Stock transfer created successfully.", data = transfer });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // Get: /StockTransferService/GetAllStockTransfers
    [HttpGet("/StockTransferService/GetAllStockTransfers")]
    public IActionResult GetAllStockTransfers()
    {
        var transfers = _stockTransferService.GetAllStockTransfers();
        return Ok(transfers);
    }

    // Get: /StockTransferService/GetStockTransferById
    [HttpGet("/StockTransferService/GetStockTransferById")]
    public IActionResult GetStockTransferById(int transferId)
    {
        var transfer = _stockTransferService.GetStockTransferById(transferId);
        if (transfer != null)
        {
            return Ok(transfer);
        }
        else
        {
            return NotFound(new { message = "Stock transfer not found." });
        }
    }

    // Get: /StockTransferService/GetStockTransfersBySourceBranchId
    [HttpGet("/StockTransferService/GetStockTransfersBySourceBranchId")]
    public IActionResult GetStockTransfersBySourceBranchId(int sourceBranchId)
    {
        var transfers = _stockTransferService.GetStockTransfersBySourceBranchId(sourceBranchId);
        return Ok(transfers);
    }

    // Get: /StockTransferService/GetStockTransfersByDestinationBranchId
    [HttpGet("/StockTransferService/GetStockTransfersByDestinationBranchId")]
    public IActionResult GetStockTransfersByDestinationBranchId(int destinationBranchId)
    {
        var transfers = _stockTransferService.GetStockTransfersByDestinationBranchId(destinationBranchId);
        return Ok(transfers);
    }
    
    // Post: /StockTransferService/CancelStockTransfer
    [HttpPost("/StockTransferService/CancelStockTransfer")]
    public IActionResult CancelStockTransfer(int transferId)
    {
        try
        {
            _stockTransferService.CancelStockTransfer(transferId);
            return Ok(new { message = "Stock transfer cancelled successfully." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    
    // Post: /StockTransferService/ApproveStockTransfer
    [HttpPost("/StockTransferService/ApproveStockTransfer")]
    public IActionResult ApproveStockTransfer(int transferId)
    {
        try
        {
            _stockTransferService.ApproveStockTransfer(transferId);
            return Ok(new { message = "Stock transfer approved successfully." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    
}
