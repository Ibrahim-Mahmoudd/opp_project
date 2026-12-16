using project.Models;
using project.Data;
using project.Services.Interface;

namespace project.Services.Implementation;

public class UserService : IUserService
{
    public UserService(PosDbContext db)
    {
        this.db = db;
    }
    private  readonly PosDbContext db;
    public void addUser(User u)
    {
        u.User_Id = 0;
        db.Users.Add(u);
        db.SaveChanges();
    }

    public void deleteUser(int id)
    {
        var user = db.Users.Find(id);
        if (user != null)
        {
            db.Users.Remove(user);
            db.SaveChanges();
        }
        else
        {
            throw new Exception("User not found.");
        }
    }

    public void updateUser(int id , User u)
    {
        var user = db.Users.Find(id);
        if (user != null)
        {
            user.F_Name = u.F_Name;
            user.L_Name = u.L_Name;
            user.Email = u.Email;
            user.Phone = u.Phone;
            var role = db.Roles.FirstOrDefault(r => r.R_Id == u.R_Id);
            if (role != null)
            {
                user.R_Id = role.R_Id;
            }
            else
            {
                throw new Exception("Role not found.");
            }
            var branch = db.Branches.FirstOrDefault(b => b.B_Id == u.B_Id);
            if (branch != null)
            {
                user.B_Id = branch.B_Id;
            }
            else
            {
                throw new Exception("Branch not found.");
            }
            
            db.SaveChanges();
        }
        else
        {
            throw new Exception("User not found.");
        }
    }

    public User searchUser(int id)
    {
        return db.Users.Find(id);
    }

    public List<User> GetAllUsers()
    {
        return db.Users.ToList();
    }

   

    public void AssignRoleToUser(int userId, string roleName)
    {
        var user = db.Users.Find(userId);
        if (user != null)
        {
            
            var role = db.Roles.FirstOrDefault(r => r.R_Name == roleName);
            if (role != null)
            {
                user.R_Id = role.R_Id;
            }
            else
            {
                throw new Exception("Role not found.");
            }
            
            db.SaveChanges();
        }
        else
        {
            throw new Exception("User not found.");
        }
    }
    public void AssignBranchToUser(int userId, int branchId)
    {
        var user = db.Users.Find(userId);
        if (user != null)
        {
            var branch = db.Branches.FirstOrDefault(b => b.B_Id == branchId);
            if (branch != null)
            {
                user.B_Id = branch.B_Id;
            }
            else
            {
                throw new Exception("Branch not found.");
            }
            
            db.SaveChanges();
        }
        else
        {
            throw new Exception("User not found.");
        }
    }

    
}
