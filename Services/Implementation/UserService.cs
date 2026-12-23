using Microsoft.EntityFrameworkCore;
using project.Models;
using project.Data;
using project.Services.Interface;

namespace project.Services.Implementation;

public class UserService : IUserService
{
    private readonly PosDbContext _db;
    public UserService(PosDbContext db) => _db = db;

    public void addUser(User u) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_User_Save @Id={null}, @FirstName={u.F_Name}, @LastName={u.L_Name}, @Phone={u.Phone}, @Email={u.Email}, @RoleId={u.R_Id}, @BranchId={u.B_Id}");

    public void deleteUser(int id) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_User_Delete @Id={id}");

    public void updateUser(int id, User u) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_User_Save @Id={id}, @FirstName={u.F_Name}, @LastName={u.L_Name}, @Phone={u.Phone}, @Email={u.Email}, @RoleId={u.R_Id}, @BranchId={u.B_Id}");

    public User searchUser(int id) =>
        _db.Users.FromSqlInterpolated($"EXEC dbo.usp_User_Get @Id={id}").AsNoTracking().FirstOrDefault()
        ?? throw new InvalidOperationException("User not found.");

    public List<User> GetAllUsers() =>
        _db.Users.FromSqlInterpolated($"EXEC dbo.usp_User_Get @Id={null}").AsNoTracking().ToList();

    public void AssignRoleToUser(int userId, string roleName) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_User_AssignRoleByName @UserId={userId}, @RoleName={roleName}");

    public void AssignBranchToUser(int userId, int branchId) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_User_AssignBranch @UserId={userId}, @BranchId={branchId}");
}
