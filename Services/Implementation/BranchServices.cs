using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using project.Services.Interface;

namespace project.Services.Implementation;

public class BranchServices : IBranchServices
{
    private readonly PosDbContext _db;
    public BranchServices(PosDbContext db) => _db = db;

    public void addBranch(Branch b) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Branch_Save @Id={null}, @Name={b.B_Name}, @Phone={b.Phone}, @Address={b.Address}, @Email={b.Email}, @ManagerId={b.Manager_Id}");

    public void deleteBranch(int id) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Branch_Delete @Id={id}");

    public void updateBranch(int id, Branch b) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Branch_Save @Id={id}, @Name={b.B_Name}, @Phone={b.Phone}, @Address={b.Address}, @Email={b.Email}, @ManagerId={b.Manager_Id}");

    public Branch searchBranch(int id) =>
        _db.Branches.FromSqlInterpolated($"EXEC dbo.usp_Branch_Get @Id={id}").AsNoTracking().FirstOrDefault()
        ?? throw new InvalidOperationException("Branch not found.");

    public List<Branch> viewAllBranchs() =>
        _db.Branches.FromSqlInterpolated($"EXEC dbo.usp_Branch_Get @Id={null}").AsNoTracking().ToList();

    public void AssignManagerToBranch(int branchId, int managerId) =>
        _db.Database.ExecuteSqlInterpolated($"EXEC dbo.usp_Branch_Save @Id={branchId}, @Name={(string?)null}, @Phone={(string?)null}, @Address={(string?)null}, @Email={(string?)null}, @ManagerId={managerId}");

    public User GetBranchManager(int branchId) =>
        _db.Users.FromSqlInterpolated($"EXEC dbo.usp_Branch_GetManager @BranchId={branchId}").AsNoTracking().FirstOrDefault()
        ?? throw new InvalidOperationException("Branch or manager not found.");
}
