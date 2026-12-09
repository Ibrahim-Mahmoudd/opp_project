using Microsoft.AspNetCore.Mvc;
using project.Models;
using Microsoft.EntityFrameworkCore.SqlServer;
using project.Data;
using project.Services.Interface;

namespace project.Controllers;

public class InventoryTransactionServiceController : Controller
{
    private readonly PosDbContext _dbContext;
    private readonly IInventoryTransactionService _inventoryTransactionService;

    public InventoryTransactionServiceController(PosDbContext dbContext, IInventoryTransactionService inventoryTransactionService)
    {
        _dbContext = dbContext;
        _inventoryTransactionService = inventoryTransactionService;
    }

    // GET: InventoryTransactionService
    [HttpGet]
    public IActionResult GetAllInventoryTransactions()
    {
        var transactions = _inventoryTransactionService.GetAllInventoryTransactions();
        return Ok(transactions);
    }

    // GET: InventoryTransactionService/{id}
    [HttpGet("{id}")]
    public IActionResult GetInventoryTransactionById(int id)
    {
        var transaction = _inventoryTransactionService.GetInventoryTransactionById(id);
        if (transaction == null)
        {
            return NotFound();  
        }
        return Ok(transaction);
    }

    // GET: InventoryTransactionService/Product/{productId}
    [HttpGet("Product/{productId}")]
    public IActionResult GetInventoryTransactionsByProductId(int productId)
    {
        var transactions = _inventoryTransactionService.GetInventoryTransactionsByProductId(productId);
        return Ok(transactions);    
    }

    // GET: InventoryTransactionService/Branch/{branchId}
    [HttpGet("Branch/{branchId}")]
    public IActionResult GetInventoryTransactionsByBranchId(int branchId)
    {
        var transactions = _inventoryTransactionService.GetInventoryTransactionsByBranchId(branchId);
        return Ok(transactions);    
    }

    // POST: InventoryTransactionService
    [HttpPost]
    public IActionResult CreateInventoryTransaction([FromBody] Inv_Tran transaction)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        else
        {
            _inventoryTransactionService.CreateInventoryTransaction(transaction);
            return Ok(new { message = "Inventory transaction created successfully.", data = transaction });
        }
    }
    
}
