using project.Models;
using project.Services.Interface;
using Microsoft.EntityFrameworkCore.SqlServer;

namespace project.Services.Interface;

public interface IInventoryTransactionService
{
    void CreateInventoryTransaction(Inv_Tran transaction);
    List<Inv_Tran> GetAllInventoryTransactions();
    Inv_Tran GetInventoryTransactionById(int transactionId);
    List<Inv_Tran> GetInventoryTransactionsByProductId(int productId);
    List<Inv_Tran> GetInventoryTransactionsByBranchId(int branchId);
}
