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

    private void PopulateSaleOptions(int? branchId = null, int? selectedUserId = null, int? selectedCustomerId = null)
    {
        ViewBag.Customers = new SelectList(
            _db.Customers.OrderBy(customer => customer.Name),
            "C_Id",
            "Name",
            selectedCustomerId);
        ViewBag.Branches = new SelectList(
            _db.Branches.OrderBy(branch => branch.B_Name),
            "B_Id",
            "B_Name",
            branchId);

        var cashiers = from user in _db.Users
                       join role in _db.Roles on user.R_Id equals role.R_Id
                       where role.R_Name.ToUpper() == "CASHIER"
                       select new
                       {
                           user.User_Id,
                           user.B_Id,
                           DisplayName = user.F_Name + " " + user.L_Name
                       };
        if (branchId.HasValue)
        {
            cashiers = cashiers.Where(user => user.B_Id == branchId.Value);
        }
        else
        {
            cashiers = cashiers.Where(_ => false);
        }
        ViewBag.Users = new SelectList(
            cashiers.OrderBy(user => user.DisplayName).ToList(),
            "User_Id",
            "DisplayName",
            selectedUserId);
        ViewBag.Products = _db.Products.OrderBy(product => product.P_Name).ToList();
    }

    [HttpGet]
    public IActionResult CreateSales()
    {
        PopulateSaleOptions();
        return View(new Sale
        {
            Sale_Date = DateOnly.FromDateTime(DateTime.Today),
            Status = "Open",
            Sale_Details = new List<Sale_Detail> { new() }
        });
    }

    [HttpGet]
    public IActionResult GetCashiersByBranch(int branchId)
    {
        var cashiers = (from user in _db.Users
                        join role in _db.Roles on user.R_Id equals role.R_Id
                        where user.B_Id == branchId && role.R_Name.ToUpper() == "CASHIER"
                        orderby user.F_Name, user.L_Name
                        select new
                        {
                            userId = user.User_Id,
                            displayName = user.F_Name + " " + user.L_Name
                        }).ToList();
        return Json(cashiers);
    }

    // POST: SalesService/CreateSales
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreateSales(Sale s)
    {
        RemoveEmptySaleDetails(s);
        if (s.Sale_Details.Count == 0)
        {
            ModelState.AddModelError(nameof(s.Sale_Details), "Add at least one valid product with a quantity greater than zero.");
        }
        if (!ModelState.IsValid)
        {
            PopulateSaleOptions(s.B_Id, s.User_Id, s.C_Id);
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
            PopulateSaleOptions(s.B_Id, s.User_Id, s.C_Id);
            return View(s);
        }
    }

    private void RemoveEmptySaleDetails(Sale sale)
    {
        var submittedDetails = sale.Sale_Details?.ToList() ?? new List<Sale_Detail>();
        var validDetails = new List<Sale_Detail>();
        for (var index = 0; index < submittedDetails.Count; index++)
        {
            var detail = submittedDetails[index];
            if (detail.P_Id > 0 && detail.Quantity > 0m)
            {
                validDetails.Add(detail);
                continue;
            }

            var prefix = $"Sale_Details[{index}]";
            foreach (var key in ModelState.Keys
                         .Where(key => key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                         .ToList())
            {
                ModelState.Remove(key);
            }
        }

        sale.Sale_Details = validDetails;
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
            _salesService.RemoveSaleItem(id, saleId);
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
    public IActionResult GetAllSales(int? branchId)
    {
        try
        {
            ViewBag.Branches = new SelectList(
                _db.Branches.OrderBy(branch => branch.B_Name),
                "B_Id",
                "B_Name",
                branchId);
            var sales = branchId.HasValue
                ? _salesService.GetSalesByBranch(branchId.Value)
                : _salesService.GetAllSales();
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
