using project.Models;
namespace project.Services.Interface;

public interface IUserService
{
    void addUser(User u);
    void deleteUser(int id);
    void updateUser(int id , User u);
    User searchUser(int id);
    List<User> GetAllUsers();
    void AssignRoleToUser(int userId, string roleName);

    void AssignBranchToUser(int userId, int branchId);
}
