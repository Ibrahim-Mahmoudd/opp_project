using project.Models;

namespace project.Services.Interface;

public interface IRoleService
{
    void addRole(Role r);
    void deleteRole(int id);
    void updateRole(int id , Role r);
    Role? searchRole(int id);
    List<Role> GetAllRoles();
    List<User> GetUsersByRole(int roleId);
}
