using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using System.Data;

namespace project.Controllers;

public class PaymentServiceController : Controller
{
    private readonly PosDbContext _db;

    public PaymentServiceController(PosDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Index()
    {
        PopulatePaymentMethodNames();
        return View(_db.Payments.ToList());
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
            .Include(sale => sale.C_IdNavigation)
            .OrderByDescending(sale => sale.Sale_Date)
            .ToList();
        ViewBag.Sales = sales;
        ViewBag.PaymentMethods = new SelectList(PaymentMethodNames.Select(method => new { Value = method.Key, Name = method.Value }), "Value", "Name");
    }

    private void PopulatePaymentMethodNames()
    {
        ViewBag.PaymentMethodNames = PaymentMethodNames;
    }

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
            using var transaction = _db.Database.BeginTransaction(IsolationLevel.Serializable);
            var sale = _db.Sales.SingleOrDefault(item => item.S_Id == payment.S_Id);
            if (sale == null)
            {
                ModelState.AddModelError(nameof(payment.S_Id), "The selected sale was not found.");
            }
            else if (payment.Amount < sale.Grand_Total)
            {
                ModelState.AddModelError(nameof(payment.Amount), "Payment cannot be less than the sale total.");
            }

            if (!ModelState.IsValid)
            {
                PopulateSales();
                return View(payment);
            }

            payment.Pay_Id = 0;
            _db.Payments.Add(payment);
            _db.SaveChanges();
            transaction.Commit();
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
            var payment = _db.Payments.Find(id);
            if (payment == null)
            {
                throw new InvalidOperationException("Payment was not found.");
            }
            _db.Payments.Remove(payment);
            _db.SaveChanges();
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
        var payment = _db.Payments.Find(id);
        if (payment == null)
        {
            TempData["ErrorMessage"] = "Payment was not found.";
            return RedirectToAction(nameof(Index));
        }

        PopulatePaymentMethodNames();
        return View(payment);
    }
}
