using Microsoft.AspNetCore.Mvc;
using project.Models;
using project.Services.Interface;
namespace project.Controllers;

public class UserController : Controller
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    // GET: /User/Index
    [HttpGet]
    public IActionResult Index()
    {
        var users = _userService.GetAllUsers();
        return Ok(users);
    }

    // GET: /User/Details/5
    [HttpGet]
    public IActionResult Details(int id)
    {
        var user = _userService.searchUser(id);
        if (user == null)
        {
            return NotFound(new { message = "User not found." });
        }
        return Ok(user);
    }

    // POST: /User/Create
    [HttpPost]
    public IActionResult Create(User u)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            _userService.addUser(u);
            return Ok(new { message = "User created successfully.", data = u });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // POST: /User/Edit/5
    [HttpPost]
    public IActionResult Edit(int id, User u)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            _userService.updateUser(id, u);
            return Ok(new { message = "User updated successfully.", data = u });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // POST: /User/Delete/5
    [HttpPost]
    public IActionResult Delete(int id)
    {
        try
        {
            _userService.deleteUser(id);
            return Ok(new { message = "User deleted successfully." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // POST: /User/AssignRole
    [HttpPost]
    public IActionResult AssignRole(int userId, string roleName)
    {
        try
        {
            _userService.AssignRoleToUser(userId, roleName);
            return Ok(new { message = $"Role '{roleName}' assigned successfully." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // POST: /User/AssignBranch
    [HttpPost]
    public IActionResult AssignBranch(int userId, int branchId)
    {
        try
        {
            _userService.AssignBranchToUser(userId, branchId);
            return Ok(new { message = $"Branch '{branchId}' assigned successfully." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}