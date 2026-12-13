using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using project.Services.Interface;

namespace project.Services.Implementation;

public class BranchServices : IBranchServices
{
    private readonly PosDbContext db;
    public BranchServices(PosDbContext db) => this.db = db;

    public void addBranch(Branch b) { db.Branches.Add(b); db.SaveChanges(); }

    public void deleteBranch(int id)
    {
        var branch = db.Branches.Find(id) ?? throw new Exception("Branch not found.");
        db.Branches.Remove(branch); db.SaveChanges();
    }

    public void updateBranch(int id, Branch b)
    {
        var branch = db.Branches.Find(id) ?? throw new Exception("Branch not found.");
        branch.B_Name = b.B_Name; branch.Address = b.Address; branch.Phone = b.Phone;
        branch.Email = b.Email; branch.Manager_Id = b.Manager_Id;
        db.SaveChanges();
    }

    public Branch searchBranch(int id)
        => db.Branches.Find(id) ?? throw new Exception("Branch not found.");

    public List<Branch> viewAllBranchs() => db.Branches.AsNoTracking().ToList();

    public void AssignManagerToBranch(int branchId, int managerId)
    {
        var branch = db.Branches.Find(branchId) ?? throw new Exception("Branch not found.");
        if (!db.Users.Any(u => u.User_Id == managerId)) throw new Exception("Manager not found.");
        branch.Manager_Id = managerId; db.SaveChanges();
    }

    public User GetBranchManager(int branchId)
    {
        var branch = db.Branches.Find(branchId) ?? throw new Exception("Branch not found.");
        return db.Users.Find(branch.Manager_Id) ?? throw new Exception("Manager not found.");
    }
}
