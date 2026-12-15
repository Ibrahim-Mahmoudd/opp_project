using Microsoft.AspNetCore.Mvc;
using project.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Services.Interface;

namespace project.Controllers;

public class CustomerServiceController : Controller
{
    private readonly PosDbContext db;
    private readonly ICustomerService _customerService;
    public CustomerServiceController(PosDbContext db, ICustomerService customerService)
    {
        this.db = db;
        _customerService = customerService;
    }

    private void PopulateBranches(int? selectedBranchId = null)
    {
        ViewBag.Branches = new SelectList(db.Branches.OrderBy(branch => branch.B_Name), "B_Id", "B_Name", selectedBranchId);
    }

    [HttpGet]
    public IActionResult CreateCustomer()
    {
        PopulateBranches();
        return View(new Customer());
    }

    // Post: /CustomerService/addCustomer
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult addCustomer(Customer c)
    {
        if (!c.B_Id.HasValue)
        {
            ModelState.AddModelError(nameof(c.B_Id), "Please select a branch.");
        }
        if (!ModelState.IsValid)
        {
            PopulateBranches(c.B_Id);
            return View("CreateCustomer", c);
        }

        try
        {
            _customerService.addCustomer(c);
            TempData["SuccessMessage"] = "Customer created successfully.";
            return RedirectToAction(nameof(viewAllCustomers));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            PopulateBranches(c.B_Id);
            return View("CreateCustomer", c);
        }
    }

    
    // Post: /CustomerService/deleteCustomer
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult deleteCustomer(int id)
    {
        try
        {
            _customerService.deleteCustomer(id);
            TempData["SuccessMessage"] = "Customer deleted successfully.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(viewAllCustomers));
    }
    
    // Post: /CustomerService/updateCustomer
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult updateCustomer(int id, Customer c)
    {
        if (!c.B_Id.HasValue)
        {
            ModelState.AddModelError(nameof(c.B_Id), "Please select a branch.");
        }
        if (id != c.C_Id)
        {
            ModelState.AddModelError(string.Empty, "The customer ID does not match the submitted customer.");
        }
        if (!ModelState.IsValid)
        {
            PopulateBranches(c.B_Id);
            return View("~/Views/CustomerService/SearchCustomer.cshtml", c);
        }

        try
        {
            _customerService.updateCustomer(id, c);
            TempData["SuccessMessage"] = "Customer updated successfully.";
            return RedirectToAction(nameof(viewAllCustomers));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            PopulateBranches(c.B_Id);
            return View("~/Views/CustomerService/SearchCustomer.cshtml", c);
        }
    }

    // Get: /CustomerService/searchCustomer
    [HttpGet]
    public IActionResult searchCustomer(int id)
    {
        try
        {
            var customer = db.Customers.Include(item => item.B_IdNavigation).FirstOrDefault(item => item.C_Id == id);
            if (customer == null)
            {
                throw new InvalidOperationException("Customer was not found.");
            }
            PopulateBranches(customer.B_Id);
            return View("SearchCustomer", customer);
        }
        catch (Exception ex)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
    }

    // Get: /CustomerService/viewAllCustomers
    [HttpGet]
    public IActionResult viewAllCustomers ()
    {
        var customers = db.Customers.Include(customer => customer.B_IdNavigation).ToList();
        return View(customers);
    }

    // Get: /CustomerService/getcustomersales
    [HttpGet]
    public IActionResult getcustomersales(int customerId)
    {
        try
        {
            var sales = _customerService.getcustomersales(customerId);
            return View("getcustomersales", sales);
        }
        catch (Exception ex)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
    }
}