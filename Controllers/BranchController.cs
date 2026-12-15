using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using project.Services.Interface;

namespace project.Controllers;

public class BranchController : Controller
{
    private readonly IBranchServices _branchServices;
    private readonly PosDbContext _db;

    public BranchController(IBranchServices branchServices, PosDbContext db)
    {
        _branchServices = branchServices;
        _db = db;
    }

    private void PopulateManagers(int? selectedManagerId = null)
    {
        var managers = _db.Users
            .OrderBy(user => user.F_Name)
            .ThenBy(user => user.L_Name)
            .Select(user => new { user.User_Id, Name = user.F_Name + " " + user.L_Name })
            .ToList();
        ViewBag.Managers = new SelectList(managers, "User_Id", "Name", selectedManagerId);
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(_db.Branches.Include(branch => branch.Manager).ToList());
    }

    [HttpGet]
    public IActionResult Create()
    {
        PopulateManagers();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Branch branch)
    {
        if (!ModelState.IsValid)
        {
            PopulateManagers(branch.Manager_Id);
            return View(branch);
        }

        try
        {
            _branchServices.addBranch(branch);
            TempData["SuccessMessage"] = "Branch created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            PopulateManagers(branch.Manager_Id);
            return View(branch);
        }
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        try
        {
            var branch = _branchServices.searchBranch(id);
            PopulateManagers(branch.Manager_Id);
            return View(branch);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Branch branch)
    {
        if (id != branch.B_Id)
        {
            ModelState.AddModelError(string.Empty, "The requested branch does not match the submitted branch.");
            branch.B_Id = id;
            PopulateManagers(branch.Manager_Id);
            return View(branch);
        }

        if (!ModelState.IsValid)
        {
            PopulateManagers(branch.Manager_Id);
            return View(branch);
        }

        try
        {
            _branchServices.updateBranch(id, branch);
            TempData["SuccessMessage"] = "Branch updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            PopulateManagers(branch.Manager_Id);
            return View(branch);
        }
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        try
        {
            var branch = _db.Branches.Include(item => item.Manager).FirstOrDefault(item => item.B_Id == id);
            if (branch == null)
            {
                throw new InvalidOperationException("Branch not found.");
            }
            return View(branch);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        try
        {
            _branchServices.deleteBranch(id);
            TempData["SuccessMessage"] = "Branch deleted successfully.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult AssignManager(int branchId)
    {
        try
        {
            var branch = _branchServices.searchBranch(branchId);
            PopulateManagers(branch.Manager_Id);
            return View(branch);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AssignManager(int branchId, int managerId)
    {
        try
        {
            _branchServices.AssignManagerToBranch(branchId, managerId);
            TempData["SuccessMessage"] = "Branch manager assigned successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            Branch branch;
            try
            {
                branch = _branchServices.searchBranch(branchId);
            }
            catch (Exception lookupException)
            {
                TempData["ErrorMessage"] = lookupException.Message;
                return RedirectToAction(nameof(Index));
            }

            PopulateManagers(branch.Manager_Id);
            return View(branch);
        }
    }

    [HttpGet]
    public IActionResult Manager(int branchId)
    {
        try
        {
            ViewBag.Branch = _branchServices.searchBranch(branchId);
            return View(_branchServices.GetBranchManager(branchId));
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }
}
