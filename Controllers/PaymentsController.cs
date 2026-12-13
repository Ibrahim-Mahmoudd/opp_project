using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using project.Services.Interface;
namespace project.Controllers;
public class PaymentsController : Controller
{
    private readonly IPaymentService service; private readonly PosDbContext db;
    public PaymentsController(IPaymentService service,PosDbContext db){this.service=service;this.db=db;}
    public IActionResult Index()=>View(service.GetAllPayments());
    public IActionResult Details(int id){try{return View(service.GetPaymentById(id));}catch{return NotFound();}}
    [HttpGet] public IActionResult Create(){LoadSales();return View();}
    [HttpPost,ValidateAntiForgeryToken] public IActionResult Create(Payment model)
    {
        if(!ModelState.IsValid){LoadSales();return View(model);}
        try{service.AddPayment(model);TempData["Success"]="Payment recorded.";return RedirectToAction(nameof(Index));}
        catch(Exception ex){ModelState.AddModelError("",ex.Message);LoadSales();return View(model);}
    }
    [HttpPost,ValidateAntiForgeryToken] public IActionResult Delete(int id)
    {
        try{service.DeletePayment(id);TempData["Success"]="Payment deleted.";}
        catch(Exception ex){TempData["Error"]=ex.Message;}
        return RedirectToAction(nameof(Index));
    }
    private void LoadSales()=>ViewBag.Sales=new SelectList(db.Sales.AsNoTracking().ToList(),"S_Id","S_Id");
}
