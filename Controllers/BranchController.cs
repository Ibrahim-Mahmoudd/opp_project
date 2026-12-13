using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using project.Services.Interface;

namespace project.Controllers;

public class BranchController : Controller
{
    private readonly IBranchServices _branches;
    private readonly PosDbContext _db;

    public BranchController(IBranchServices branches, PosDbContext db)
    {
        _branches = branches;
        _db = db;
    }

    public IActionResult Index() => View(_branches.viewAllBranchs());

    public IActionResult Details(int id)
    {
        try { return View(_branches.searchBranch(id)); }
        catch (Exception ex) { TempData["Error"] = ex.Message; return RedirectToAction(nameof(Index)); }
    }

    [HttpGet]
    public IActionResult Create()
    {
        LoadManagers();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Branch branch)
    {
        if (!ModelState.IsValid) { LoadManagers(); return View(branch); }
        try { _branches.addBranch(branch); TempData["Success"] = "Branch created."; return RedirectToAction(nameof(Index)); }
        catch (Exception ex) { ModelState.AddModelError("", ex.Message); LoadManagers(); return View(branch); }
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        try { var branch = _branches.searchBranch(id); LoadManagers(); return View(branch); }
        catch (Exception ex) { TempData["Error"] = ex.Message; return RedirectToAction(nameof(Index)); }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Branch branch)
    {
        if (id != branch.B_Id) return BadRequest();
        if (!ModelState.IsValid) { LoadManagers(); return View(branch); }
        try { _branches.updateBranch(id, branch); TempData["Success"] = "Branch updated."; return RedirectToAction(nameof(Index)); }
        catch (Exception ex) { ModelState.AddModelError("", ex.Message); LoadManagers(); return View(branch); }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        try { _branches.deleteBranch(id); TempData["Success"] = "Branch deleted."; }
        catch (Exception ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }

    private void LoadManagers()
        => ViewBag.Managers = new SelectList(_db.Users.AsNoTracking()
            .Select(u => new { u.User_Id, Name = u.F_Name + " " + u.L_Name })
            .ToList(), "User_Id", "Name");
}
