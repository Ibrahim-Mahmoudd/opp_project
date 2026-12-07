using project.Data;
using project.Models;
using project.Services.Interface;
using Microsoft.EntityFrameworkCore.SqlServer;

namespace project.Services.Implementation;

public class BranchServices : IBranchServices
{
    private readonly PosDbContext db;
    public BranchServices(PosDbContext db)
    {
        this.db = db;
    }
    public void addBranch(Branch b)
    {
        db.Branches.Add(b);
        db.SaveChanges();
    }

    public void deleteBranch(int id)
    {
        var branch = db.Branches.Find(id);
        if (branch != null)
        {
            db.Branches.Remove(branch);
            db.SaveChanges();
        }
        else
        {
            throw new Exception("Branch not found.");
        }
        
    }

    public void updateBranch(int id , Branch b)
    {
        var branch = db.Branches.Find(id);
        if (branch != null)
        {
            branch.B_Name = b.B_Name;
            branch.Address = b.Address;
            branch.Phone = b.Phone;
            branch.Email = b.Email;
            branch.Manager_Id = b.Manager_Id;
            
            db.SaveChanges();
        }
        else
        {
            throw new Exception("Branch not found.");
        }
        throw new NotImplementedException();
    }

    public Branch searchBranch(int id)
    {
        var branch = db.Branches.Find(id);
        if (branch != null)
        {
            return branch;
        }
        else
        {
            throw new Exception("Branch not found.");
        }
    }

    public List<Branch> viewAllBranchs()
    {
        return db.Branches.ToList();
        
    }    
}
