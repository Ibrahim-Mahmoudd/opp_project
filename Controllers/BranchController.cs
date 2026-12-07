using Microsoft.AspNetCore.Mvc;
using project.Models;
using Microsoft.EntityFrameworkCore.SqlServer;
using project.Data;
using project.Services.Interface;
using project.Services.Implementation;
using System;
using System.Collections.Generic;
namespace project.Controllers;

public class BranchController : Controller
{
    private readonly PosDbContext db;
    private readonly IBranchServices _branchServices ;
    public BranchController(PosDbContext db)
    {
    
        this.db = db;
    }

    public IActionResult addBranch(Branch b )
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            _branchServices.addBranch(b);
            return Ok(new { message = "Branch created successfully.", data = b });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        
        
    }
    
    public IActionResult deleteBranch(int id)
    {
        _branchServices.deleteBranch(id);
        return Ok (new { message = "Branch deleted successfully." });
    }
    

    public IActionResult updateBranch(int id , Branch b)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            _branchServices.updateBranch(id, b);
            return Ok(new { message = "Branch updated successfully.", data = b });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    

    public IActionResult searchBranch(int id)
    {
        var b_ =_branchServices.searchBranch(id);
        return Ok (b_);
    }

    public IActionResult viewAllBranchs ()
    {
        var branches = _branchServices.viewAllBranchs();
        return Ok(branches);
    }

}
