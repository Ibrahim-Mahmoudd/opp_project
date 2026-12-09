using Microsoft.AspNetCore.Mvc;
using project.Models;
using Microsoft.EntityFrameworkCore.SqlServer;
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

    // Post: /CustomerService/addCustomer
    [HttpPost]
    public IActionResult addCustomer(Customer c )
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            _customerService.addCustomer(c);
            return Ok(new { message = "Customer created successfully.", data = c });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        
        
    }

    
    // Delete: /CustomerService/deleteCustomer
    [HttpDelete]
    public IActionResult deleteCustomer(int id)
    {
        _customerService.deleteCustomer(id);
        return Ok (new { message = "Customer deleted successfully." });
    }
    
    // Put: /CustomerService/updateCustomer
    [HttpPut]
    public IActionResult updateCustomer(int id , Customer c)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            _customerService.updateCustomer(id, c);
            return Ok(new { message = "Customer updated successfully.", data = c });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    
    // Get: /CustomerService/searchCustomer
    [HttpGet]
    public IActionResult searchCustomer(int id)
    {
        try
        {
            var customer = _customerService.searchCustomer(id);
            return Ok(new { message = "Customer found.", data = customer });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // Get: /CustomerService/viewAllCustomers
    [HttpGet]
    public IActionResult viewAllCustomers ()
    {
        var customers = _customerService.viewAllCustomers();
        return Ok (customers);
    }

    // Get: /CustomerService/getcustomersales
    [HttpGet]
    public IActionResult getcustomersales(int customerId)
    {
        try
        {
            var sales = _customerService.getcustomersales(customerId);
            return Ok(new { message = "Customer sales retrieved successfully.", data = sales });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}