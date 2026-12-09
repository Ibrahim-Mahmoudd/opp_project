using Microsoft.AspNetCore.Mvc;
using project.Models;
using project.Data;
using project.Services.Interface;


namespace project.Controllers;

public class SalesService : Controller
{
    private readonly ISalesService _salesService;

    public SalesService(ISalesService salesService)
    {
        _salesService = salesService;
    }

    // POST: SalesService/CreateSales
    [HttpPost]
    public IActionResult CreateSales(Sale s)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            _salesService.createsales(s);
            return Ok(new { message = "Sales created successfully.", data = s });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // POST: SalesService/AddSaleItem
    [HttpPost]
    public IActionResult AddSaleItem(Sale_Detail s)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            _salesService.AddSaleItem(s);
            return Ok(new { message = "Sale item added successfully.", data = s });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // DELETE: SalesService/RemoveSaleItem/{id}
    [HttpDelete]
    public IActionResult RemoveSaleItem(int id)
    {
        try
        {
            _salesService.RemoveSaleItem(id);
            return Ok(new { message = "Sale item removed successfully." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // POST: SalesService/CalculateLineItemTotal/{saleDetailId}
    [HttpPost]
    public IActionResult CalculateLineItemTotal(int saleDetailId)
    {
        try
        {
            _salesService.CalculateLineItemTotal(saleDetailId);
            return Ok(new { message = "Line item total calculated successfully." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // POST: SalesService/CalculateTotal/{saleId}
    [HttpPost]
    public IActionResult CalculateTotal(int saleId)
    {
        try
        {
            _salesService.calculateTotal(saleId);
            return Ok(new { message = "Sale total calculated successfully." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // POST: SalesService/CancelSale/{saleId}
    [HttpPost]
    public IActionResult CancelSale(int saleId)
    {
        try
        {
            _salesService.cancelSale(saleId);
            return Ok(new { message = "Sale cancelled successfully." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // POST: SalesService/CompleteSale/{saleId}
    [HttpPost]
    public IActionResult CompleteSale(int saleId)
    {
        try
        {
            _salesService.completeSale(saleId);
            return Ok(new { message = "Sale completed successfully." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // GET: SalesService/GetSaleById/{saleId}
    [HttpGet]
    public IActionResult GetSaleById(int saleId)
    {
        try
        {
            var sale = _salesService.GetSaleById(saleId);
            return Ok(sale);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // GET: SalesService/GetAllSales
    [HttpGet]
    public IActionResult GetAllSales()
    {
        try
        {
            var sales = _salesService.GetAllSales();
            return Ok(sales);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // GET: SalesService/GetSalesByBranch/{branchId}
    [HttpGet]
    public IActionResult GetSalesByBranch(int branchId)
    {
        try
        {
            var sales = _salesService.GetSalesByBranch(branchId);
            return Ok(sales);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // GET: SalesService/GetSalesByDateRange?startDate=YYYY-MM-DD&endDate=YYYY-MM-DD
    [HttpGet]
    public IActionResult GetSalesByDateRange(DateOnly startDate, DateOnly endDate)
    {
        if (startDate > endDate)
        {
            return BadRequest(new { error = "Start date cannot be after end date." });
        }

        try
        {
            var sales = _salesService.GetSalesByDateRange(startDate, endDate);
            return Ok(sales);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
