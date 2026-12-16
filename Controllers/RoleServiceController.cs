using Microsoft.AspNetCore.Mvc;
using project.Models;
using project.Services.Interface;
using project.Data;
namespace project.Controllers;

public class RoleServiceController : Controller
{
    private readonly PosDbContext db;
    private readonly IRoleService _roleService;
    public RoleServiceController(PosDbContext db, IRoleService roleService)
    {
        this.db = db;
        _roleService = roleService;
    }
    [HttpGet]
    public IActionResult CreateRole()
    {
        return View(new Role());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult addRole(Role r)
    {
        if (!ModelState.IsValid)
        {
            return View("CreateRole", r);
        }

        try
        {
            _roleService.addRole(r);
            TempData["SuccessMessage"] = "Role created successfully.";
            return RedirectToAction(nameof(GetAllRoles));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View("CreateRole", r);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult deleteRole(int id)
    {
        try
        {
            _roleService.deleteRole(id);
            TempData["SuccessMessage"] = "Role deleted successfully.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(GetAllRoles));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult updateRole(int id, Role r)
    {
        if (id != r.R_Id)
        {
            ModelState.AddModelError(string.Empty, "The role ID does not match the submitted role.");
        }
        if (!ModelState.IsValid)
        {
            return View("~/Views/RoleService/SearchRole.cshtml", r);
        }

        try
        {
            _roleService.updateRole(id, r);
            TempData["SuccessMessage"] = "Role updated successfully.";
            return RedirectToAction(nameof(GetAllRoles));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View("~/Views/RoleService/SearchRole.cshtml", r);
        }
    }
    public IActionResult searchRole(int id)
    {
        var role = _roleService.searchRole(id);
        if (role == null)
        {
            return NotFound();
        }

        return View("SearchRole", role);
    }
    public IActionResult GetAllRoles()
    {
        var roles = _roleService.GetAllRoles();
        return View(roles);
    }   
    public IActionResult GetUsersByRole(int roleId)
    {
        if (_roleService.searchRole(roleId) == null)
        {
            return NotFound();
        }
        var users = _roleService.GetUsersByRole(roleId);
        ViewBag.RoleName = db.Roles.Where(role => role.R_Id == roleId).Select(role => role.R_Name).FirstOrDefault() ?? $"Role #{roleId}";
        ViewBag.BranchNames = db.Branches.ToDictionary(branch => branch.B_Id, branch => branch.B_Name);
        return View("GetUsersByRole", users);
    }
}