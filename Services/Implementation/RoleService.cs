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
        db.Roles.Add(r);
        db.SaveChanges();
    }
    public void deleteRole(int id)
    {
        var role = db.Roles.Find(id);
        if (role != null)
        {
            db.Roles.Remove(role);
            db.SaveChanges();
        }
    }
    public void updateRole(int id, Role r)
    {
        var role = db.Roles.Find(id);
        if (role != null)
        {
            role.R_Name = r.R_Name;
            role.Description = r.Description;
            db.SaveChanges();
        }
    }
    public Role searchRole(int id)
    {
        return db.Roles.Find(id);
    }
    public List<Role> GetAllRoles()
    {
        return db.Roles.ToList();
    }
    public List<User> GetUsersByRole(int roleId)
    {
        return db.Users.Where(u => u.R_Id == roleId).ToList();
    }
}
    

