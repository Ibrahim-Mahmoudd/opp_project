using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using project.Data;
using project.Models;
using project.Services.Interface;
namespace project.Controllers;

public class UserController : Controller
{
    private readonly IUserService _userService;
    private readonly PosDbContext _db;

    public UserController(IUserService userService, PosDbContext db)
    {
        _userService = userService;
        _db = db;
    }

    private void PopulateAssignmentOptions(int? selectedRoleId = null, int? selectedBranchId = null)
    {
        var roles = _db.Roles.OrderBy(role => role.R_Name).ToList();
        var selectedRoleName = roles.FirstOrDefault(role => role.R_Id == selectedRoleId)?.R_Name;
        ViewBag.Roles = new SelectList(roles, "R_Id", "R_Name", selectedRoleId);
        ViewBag.Branches = new SelectList(_db.Branches.OrderBy(branch => branch.B_Name), "B_Id", "B_Name", selectedBranchId);
        ViewBag.RoleNamesOptions = new SelectList(roles, "R_Name", "R_Name", selectedRoleName);
    }

    private void PopulateAssignmentNames()
    {
        ViewBag.RoleNames = _db.Roles.ToDictionary(role => role.R_Id, role => role.R_Name);
        ViewBag.BranchNames = _db.Branches.ToDictionary(branch => branch.B_Id, branch => branch.B_Name);
    }

    // GET: /User/Index
    [HttpGet]
    public IActionResult Index()
    {
        var users = _userService.GetAllUsers();
        PopulateAssignmentNames();
        return View(users);
    }

    // GET: /User/Details/5
    [HttpGet]
    public IActionResult Details(int id)
    {
        var user = _userService.searchUser(id);
        PopulateAssignmentNames();
        if (user != null)
        {
            PopulateAssignmentOptions(user.R_Id, user.B_Id);
        }
        if (user == null)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
        return View(user);
    }

    [HttpGet]
    public IActionResult Create()
    {
        PopulateAssignmentOptions();
        return View();
    }

    // POST: /User/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(User u)
    {
        if (!ModelState.IsValid)
        {
            PopulateAssignmentOptions();
            return View(u);
        }

        try
        {
            _userService.addUser(u);
            TempData["SuccessMessage"] = "User created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            PopulateAssignmentOptions();
            return View(u);
        }
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var user = _userService.searchUser(id);
        if (user == null)
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
        PopulateAssignmentOptions();
        return View(user);
    }

    // POST: /User/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, User u)
    {
        if (id != u.User_Id)
        {
            ModelState.AddModelError(string.Empty, "The user ID does not match the submitted user.");
        }
        if (!ModelState.IsValid)
        {
            PopulateAssignmentOptions();
            return View(u);
        }

        try
        {
            _userService.updateUser(id, u);
            TempData["SuccessMessage"] = "User updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            PopulateAssignmentOptions();
            return View(u);
        }
    }

    // POST: /User/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        try
        {
            _userService.deleteUser(id);
            TempData["SuccessMessage"] = "User deleted successfully.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    // POST: /User/AssignRole
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AssignRole(int userId, string roleName)
    {
        try
        {
            _userService.AssignRoleToUser(userId, roleName);
            TempData["SuccessMessage"] = "User role updated successfully.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(Details), new { id = userId });
    }

    // POST: /User/AssignBranch
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AssignBranch(int userId, int branchId)
    {
        try
        {
            _userService.AssignBranchToUser(userId, branchId);
            TempData["SuccessMessage"] = "User branch updated successfully.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(Details), new { id = userId });
    }
}