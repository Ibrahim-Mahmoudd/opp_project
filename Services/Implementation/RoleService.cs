using project.Data;
using project.Models;
using project.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace project.Services.Implementation;

public class RoleService : IRoleService
{
    private readonly PosDbContext db;
    public RoleService(PosDbContext db)
    {
        this.db = db;
    }
    public void addRole(Role r)
    {
        r.R_Id = 0;
        db.Roles.Add(r);
        db.SaveChanges();
    }
    public void deleteRole(int id)
    {
        var role = db.Roles.Find(id)
            ?? throw new InvalidOperationException("Role not found.");
        db.Roles.Remove(role);
        db.SaveChanges();
    }
    public void updateRole(int id, Role r)
    {
        var role = db.Roles.Find(id)
            ?? throw new InvalidOperationException("Role not found.");
        role.R_Name = r.R_Name;
        role.Description = r.Description;
        db.SaveChanges();
    }
    public Role? searchRole(int id)
    {
        return db.Roles.Find(id);
    }
    public List<Role> GetAllRoles()
    {
        return db.Roles.ToList();
    }
    public List<User> GetUsersByRole(int roleId)
    {
        if (!db.Roles.Any(role => role.R_Id == roleId))
        {
            throw new InvalidOperationException("Role not found.");
        }
        return db.Users.Where(u => u.R_Id == roleId).ToList();
    }
}
    

