using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using project.Models;
using project.Data;
using project.Services.Interface;


namespace project.Controllers;

public class SalesServiceController : Controller
{
    private readonly ISalesService _salesService;
    private readonly PosDbContext _db;

    public SalesServiceController(ISalesService salesService, PosDbContext db)
    {
        _salesService = salesService;
        _db = db;
    }

    private void PopulateSaleOptions()
    {
        ViewBag.Customers = new SelectList(_db.Customers.OrderBy(customer => customer.Name), "C_Id", "Name");
        ViewBag.Branches = new SelectList(_db.Branches.OrderBy(branch => branch.B_Name), "B_Id", "B_Name");
        ViewBag.Users = new SelectList(_db.Users.OrderBy(user => user.F_Name), "User_Id", "F_Name");
        ViewBag.Products = _db.Products.OrderBy(product => product.P_Name).ToList();
        

    }

    [HttpGet]
    public IActionResult CreateSales()
    {
        PopulateSaleOptions();
        return View(new Sale { Sale_Date = DateOnly.FromDateTime(DateTime.Today), Status = "Open" });
    }

    // POST: SalesService/CreateSales
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreateSales(Sale s)
    {
        if (!ModelState.IsValid)
        {
            PopulateSaleOptions();
            return View(s);
        }

        try
        {
            _salesService.createsales(s);
            TempData["SuccessMessage"] = "Sale created successfully.";
            return RedirectToAction(nameof(GetAllSales));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            PopulateSaleOptions();
            return View(s);
        }
    }

    // POST: SalesService/AddSaleItem
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddSaleItem(Sale_Detail s)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Enter valid sale item details.";
            return RedirectToAction(nameof(GetSaleById), new { saleId = s.S_Id });
        }

        try
        {
            _salesService.AddSaleItem(s);
            TempData["SuccessMessage"] = "Sale item added successfully.";
            return RedirectToAction(nameof(GetSaleById), new { saleId = s.S_Id });
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(GetSaleById), new { saleId = s.S_Id });
        }
    }

    // POST: SalesService/RemoveSaleItem/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RemoveSaleItem(int id, int saleId)
    {
        try
        {
            _salesService.RemoveSaleItem(id);
            _salesService.calculateTotal(saleId);
            TempData["SuccessMessage"] = "Sale item removed.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(GetSaleById), new { saleId });
    }

    // POST: SalesService/CalculateLineItemTotal/{saleDetailId}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CalculateLineItemTotal(int saleDetailId)
    {
        try
        {
            _salesService.CalculateLineItemTotal(saleDetailId);
            TempData["SuccessMessage"] = "Sale item total recalculated.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(GetAllSales));
    }

    // POST: SalesService/CalculateTotal/{saleId}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CalculateTotal(int saleId)
    {
        try
        {
            _salesService.calculateTotal(saleId);
            TempData["SuccessMessage"] = "Sale total recalculated.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(GetSaleById), new { saleId });
    }

    // POST: SalesService/CancelSale/{saleId}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CancelSale(int saleId)
    {
        try
        {
            _salesService.cancelSale(saleId);
            TempData["SuccessMessage"] = "Sale cancelled.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(GetSaleById), new { saleId });
    }

    // POST: SalesService/CompleteSale/{saleId}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CompleteSale(int saleId)
    {
        try
        {
            _salesService.completeSale(saleId);
            TempData["SuccessMessage"] = "Sale completed.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(GetSaleById), new { saleId });
    }

    // GET: SalesService/GetSaleById/{saleId}
    [HttpGet]
    public IActionResult GetSaleById(int saleId)
    {
        try
        {
            var products = _db.Products.OrderBy(product => product.P_Name).ToList();
            ViewBag.Products = products;
            ViewBag.ProductPrices = products.ToDictionary(p => p.P_Id, p => p.Cost_Price);
            var sale = _salesService.GetSaleById(saleId);
            PopulateSaleOptions();
            return View("GetSaleById", sale);
        }
        catch (Exception ex)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
    }

    // GET: SalesService/GetAllSales
    [HttpGet]
    public IActionResult GetAllSales()
    {
        try
        {
            var sales = _salesService.GetAllSales();
            return View(sales);
        }
        catch (Exception ex)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
    }

    // GET: SalesService/GetSalesByBranch/{branchId}
    [HttpGet]
    public IActionResult GetSalesByBranch(int branchId)
    {
        try
        {
            var sales = _salesService.GetSalesByBranch(branchId);
            return View("GetSalesByBranch", sales);
        }
        catch (Exception ex)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
    }

    // GET: SalesService/GetSalesByDateRange?startDate=YYYY-MM-DD&endDate=YYYY-MM-DD
    [HttpGet]
    public IActionResult GetSalesByDateRange(DateOnly startDate, DateOnly endDate)
    {
        if (startDate > endDate)
        {
            ModelState.AddModelError(string.Empty, "The start date must be on or before the end date.");
            return View("GetSalesByDateRange", new List<Sale>());
        }

        try
        {
            var sales = _salesService.GetSalesByDateRange(startDate, endDate);
            return View("GetSalesByDateRange", sales);
        }
        catch (Exception ex)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
    }
}
