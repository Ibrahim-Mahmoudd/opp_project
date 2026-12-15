using project.Models;
using project.Services.Interface;
using Microsoft.EntityFrameworkCore;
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
        return _dbContext.Stock_Trans
            .Include(transfer => transfer.From_B)
                .ThenInclude(purchase => purchase.S_IdNavigation)
            .Include(transfer => transfer.To_B)
            .ToList();
    }

    public Stock_Tran GetStockTransferById(int transferId)
    {
        return _dbContext.Stock_Trans
            .Include(transfer => transfer.From_B)
                .ThenInclude(purchase => purchase.S_IdNavigation)
            .Include(transfer => transfer.To_B)
            .FirstOrDefault(transfer => transfer.Trans_Id == transferId);
    }

    

    public List<Stock_Tran> GetStockTransfersBySourceBranchId(int sourceBranchId)
    {
        return _dbContext.Stock_Trans
            .Where(transfer => transfer.From_B_Id == sourceBranchId)
            .Include(transfer => transfer.From_B)
                .ThenInclude(purchase => purchase.S_IdNavigation)
            .Include(transfer => transfer.To_B)
            .ToList();
    }

    public List<Stock_Tran> GetStockTransfersByDestinationBranchId(int destinationBranchId)
    {
        return _dbContext.Stock_Trans
            .Where(transfer => transfer.To_B_Id == destinationBranchId)
            .Include(transfer => transfer.From_B)
                .ThenInclude(purchase => purchase.S_IdNavigation)
            .Include(transfer => transfer.To_B)
            .ToList();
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
