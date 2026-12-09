using project.Models;


namespace project.Services.Interface;

public interface IStockTransferService
{
    void CreateStockTransfer(Stock_Tran transfer);
    List<Stock_Tran> GetAllStockTransfers();
    Stock_Tran GetStockTransferById(int transferId);
    List<Stock_Tran> GetStockTransfersBySourceBranchId(int sourceBranchId);
    List<Stock_Tran> GetStockTransfersByDestinationBranchId(int destinationBranchId);    
    void CancelStockTransfer(int transferId);
    void ApproveStockTransfer(int transferId);
}
