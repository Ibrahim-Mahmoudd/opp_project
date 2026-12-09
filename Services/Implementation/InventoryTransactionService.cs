using project.Models;
using project.Data;
using project.Services.Interface;
using Microsoft.EntityFrameworkCore;


namespace project.Services.Implementation;

public class InventoryTransactionService : IInventoryTransactionService
{
    private readonly PosDbContext _dbContext;

    public InventoryTransactionService(PosDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void CreateInventoryTransaction(Inv_Tran transaction)
    {
        _dbContext.Inv_Trans.Add(transaction);
        _dbContext.SaveChanges();
    }

    public List<Inv_Tran> GetAllInventoryTransactions()
    {
        var transactions = _dbContext.Inv_Trans.ToList();
        return transactions;
    }

    public Inv_Tran GetInventoryTransactionById(int transactionId)
    {
        var transaction = _dbContext.Inv_Trans.Find(transactionId);
        return transaction;
    }

    public List<Inv_Tran> GetInventoryTransactionsByProductId(int productId)
    {
        var transactions = _dbContext.Inv_Trans
            .Where(t => t.P_Id == productId)
            .ToList();
        return transactions;
    }

    public List<Inv_Tran> GetInventoryTransactionsByBranchId(int branchId)
    {
        var transactions = _dbContext.Inv_Trans
            .Where(t => t.B_Id == branchId)
            .ToList();
        return transactions;
    }    
}
