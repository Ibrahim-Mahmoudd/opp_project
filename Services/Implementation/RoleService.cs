using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using project.Services.Interface;

namespace project.Services.Implementation;

public class RoleService : IRoleService
{
    private readonly PosDbContext _db;
    public RoleService(PosDbContext db) => _db = db;

    public void addRole(Role r) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Role_Save @Id={null}, @Name={r.R_Name}, @Description={r.Description}");

    public void deleteRole(int id) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Role_Delete @Id={id}");

    public void updateRole(int id, Role r) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Role_Save @Id={id}, @Name={r.R_Name}, @Description={r.Description}");

    public Role? searchRole(int id) =>
        _db.Roles.FromSqlInterpolated($"EXEC dbo.usp_Role_Get @Id={id}").AsNoTracking().FirstOrDefault();

    public List<Role> GetAllRoles() =>
        _db.Roles.FromSqlInterpolated($"EXEC dbo.usp_Role_Get @Id={null}").AsNoTracking().ToList();

    public List<User> GetUsersByRole(int roleId) =>
        _db.Users.FromSqlInterpolated($"EXEC dbo.usp_Role_GetUsers @RoleId={roleId}").AsNoTracking().ToList();
}
