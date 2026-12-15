using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.SqlServer;
using project.Data;
using project.Models;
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
        return View(transactions);
    }

    // GET: InventoryTransactionService/{id}
    [HttpGet("/InventoryTransactionService/{id:int}")]
    public IActionResult GetInventoryTransactionById(int id)
    {
        var transaction = _inventoryTransactionService.GetInventoryTransactionById(id);
        if (transaction == null)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });  
        }
        return View("GetInventoryTransactionById", transaction);
    }

    // GET: InventoryTransactionService/Product/{productId}
    [HttpGet("/InventoryTransactionService/Product/{productId:int}")]
    [HttpGet("/InventoryTransactionService/Product")]
    public IActionResult GetInventoryTransactionsByProductId(int productId)
    {
        var transactions = _inventoryTransactionService.GetInventoryTransactionsByProductId(productId);
        return View("GetInventoryTransactionsByProductId", transactions);
    }

    // GET: InventoryTransactionService/Branch/{branchId}
    [HttpGet("/InventoryTransactionService/Branch/{branchId:int}")]
    [HttpGet("/InventoryTransactionService/Branch")]
    public IActionResult GetInventoryTransactionsByBranchId(int branchId)
    {
        var transactions = _inventoryTransactionService.GetInventoryTransactionsByBranchId(branchId);
        return View("GetInventoryTransactionsByBranchId", transactions);
    }

    
    private void LoadDropdowns()
    {
        // تأكد من أسماء الأعمدة في جداولك:
        // الفرع: غالباً B_Id و B_Name
        ViewBag.Branches = new SelectList(_dbContext.Branches.ToList(), "B_Id", "B_Name");

        // المنتج: غالباً P_Id و P_Name (أو Name حسب اسم العمود في موديل المنتج)
        ViewBag.Products = new SelectList(_dbContext.Products.ToList(), "P_Id", "P_Name");

        // المستخدم: غالباً User_Id أو Id، والاسم F_Name (أو دمج الاسم الأول والأخير)
        var users = _dbContext.Users
            .Select(u => new { u.User_Id, FullName = u.F_Name + " " + u.L_Name })
            .ToList();
        ViewBag.Users = new SelectList(users, "User_Id", "FullName");
    }

    [HttpGet]
    public IActionResult CreateInventoryTransaction()
    {
        LoadDropdowns();
       
        return View(new Inv_Tran { Created_At = DateTime.Now.ToString("yyyy-MM-ddTHH:mm") });
    }
    // POST: InventoryTransactionService
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreateInventoryTransaction(Inv_Tran model)
    {
        if (!ModelState.IsValid)
        {
            LoadDropdowns(); // مهم جداً لكي لا تفرغ القوائم إذا فشل الحفظ
            return View(model);
        }

        // باقي كود الحفظ...
        _dbContext.Inv_Trans.Add(model);
        _dbContext.SaveChanges();
        return RedirectToAction(nameof(GetAllInventoryTransactions));
    }

}
