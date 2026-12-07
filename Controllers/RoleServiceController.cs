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
    }
    public IActionResult addRole(Role r)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            _roleService.addRole(r);
            return Ok(new { message = "Role created successfully.", data = r });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    public IActionResult deleteRole(int id)
    {
        _roleService.deleteRole(id);
        return Ok(new { message = "Role deleted successfully." });
    }
    public IActionResult updateRole(int id, Role r)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            _roleService.updateRole(id, r);
            return Ok(new { message = "Role updated successfully.", data = r });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    public IActionResult searchRole(int id)
    {
        var role = _roleService.searchRole(id);
        return Ok(role);
    }
    public IActionResult GetAllRoles()
    {
        var roles = _roleService.GetAllRoles();
        return Ok(roles);
    }   
    public IActionResult GetUsersByRole(int roleId)
    {
        var users = _roleService.GetUsersByRole(roleId);
        return Ok(users);
    }
}