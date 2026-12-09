using project.Models;
using project.Services.Interface;
using Microsoft.EntityFrameworkCore.SqlServer;
using project.Data;
using System;


namespace project.Services.Implementation;

public class StockTransferService : IStockTransferService
{
    private readonly PosDbContext _dbContext;

    public StockTransferService(PosDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void CreateStockTransfer(Stock_Tran transfer)
    {
        _dbContext.Stock_Trans.Add(transfer);
        _dbContext.SaveChanges();
    }

    public List<Stock_Tran> GetAllStockTransfers()
    {
        var transfers = _dbContext.Stock_Trans.ToList();
        return transfers;
    }

    public Stock_Tran GetStockTransferById(int transferId)
    {
        var transfer = _dbContext.Stock_Trans.Find(transferId);
        return transfer;
    }

    

    public List<Stock_Tran> GetStockTransfersBySourceBranchId(int sourceBranchId)
    {
        var transfers = _dbContext.Stock_Trans.Where(t => t.From_B_Id == sourceBranchId).ToList();
        return transfers;
    }

    public List<Stock_Tran> GetStockTransfersByDestinationBranchId(int destinationBranchId)
    {
        var transfers = _dbContext.Stock_Trans.Where(t => t.To_B_Id == destinationBranchId).ToList();
        return transfers;
    }

    public void CancelStockTransfer(int transferId)
    {
        var transfer = _dbContext.Stock_Trans.Find(transferId);
        if (transfer != null)
        {
            transfer.Status = "Cancelled";
            _dbContext.SaveChanges();
        }
    }

    public void ApproveStockTransfer(int transferId)
    {
        var transfer = _dbContext.Stock_Trans.Find(transferId);
        if (transfer != null)
        {
            transfer.Status = "Approved";
            _dbContext.SaveChanges();
        }
    }

}
