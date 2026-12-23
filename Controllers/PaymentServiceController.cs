using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;

namespace project.Controllers;

public class PaymentServiceController : Controller
{
    private readonly PosDbContext _db;

    public PaymentServiceController(PosDbContext db) => _db = db;

    [HttpGet]
    public IActionResult Index()
    {
        PopulatePaymentMethodNames();
        var payments = _db.Payments
            .FromSqlInterpolated($"EXEC dbo.usp_Payment_Get @PaymentId={null}")
            .AsNoTracking().ToList();
        return View(payments);
    }

    [HttpGet]
    public IActionResult Create()
    {
        PopulateSales();
        return View(new Payment { Pay_Date = DateOnly.FromDateTime(DateTime.Today), Notes = string.Empty });
    }

    private static readonly IReadOnlyDictionary<int, string> PaymentMethodNames = new Dictionary<int, string>
    {
        [1] = "Cash",
        [2] = "Card",
        [3] = "Bank transfer",
        [4] = "Digital wallet"
    };

    private void PopulateSales()
    {
        var sales = _db.Sales
            .FromSqlInterpolated($"EXEC dbo.usp_Payment_GetSales")
            .AsNoTracking().ToList();

        var customerIds = sales.Select(x => x.C_Id).Distinct().ToArray();
        var customers = _db.Customers.AsNoTracking()
            .Where(x => customerIds.Contains(x.C_Id))
            .ToDictionary(x => x.C_Id);
        foreach (var sale in sales)
            sale.C_IdNavigation = customers[sale.C_Id];

        ViewBag.Sales = sales;
        ViewBag.PaymentMethods = new SelectList(
            PaymentMethodNames.Select(method => new { Value = method.Key, Name = method.Value }),
            "Value", "Name");
    }

    private void PopulatePaymentMethodNames() =>
        ViewBag.PaymentMethodNames = PaymentMethodNames;

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Payment payment)
    {
        if (!ModelState.IsValid)
        {
            PopulateSales();
            return View(payment);
        }

        try
        {
            _db.Database.ExecuteSqlInterpolated($@"
                EXEC dbo.usp_Payment_Create
                    @PaymentDate={payment.Pay_Date},
                    @Amount={payment.Amount},
                    @PaymentMethod={payment.Payment_Method},
                    @ReferenceNo={payment.Reference_No},
                    @Notes={payment.Notes},
                    @SaleId={payment.S_Id}");

            TempData["SuccessMessage"] = "Payment recorded successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            PopulateSales();
            return View(payment);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        try
        {
            _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Payment_Delete @PaymentId={id}");
            TempData["SuccessMessage"] = "Payment deleted successfully.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        var payment = _db.Payments
            .FromSqlInterpolated($"EXEC dbo.usp_Payment_Get @PaymentId={id}")
            .AsNoTracking().FirstOrDefault();
        if (payment == null)
        {
            TempData["ErrorMessage"] = "Payment was not found.";
            return RedirectToAction(nameof(Index));
        }

        payment.S_IdNavigation = _db.Sales
            .AsNoTracking().FirstOrDefault(x => x.S_Id == payment.S_Id)!;

        PopulatePaymentMethodNames();
        return View(payment);
    }
}
