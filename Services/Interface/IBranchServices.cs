using project.Models;

namespace project.Services.Interface;

public interface IBranchServices
{
    void addBranch(Branch b);
    void deleteBranch(int id);

    void updateBranch(int id , Branch b);

    Branch searchBranch(int id);

    List<Branch> viewAllBranchs();




}
