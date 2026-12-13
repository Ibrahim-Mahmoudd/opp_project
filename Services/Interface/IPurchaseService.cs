using project.Models;

namespace project.Services.Interface;

public interface IPurchaseServices
{
    Purchase CreatePurchase(Purchase purchase);
    void AddPurchaseItem(Purchase_Detail detail);
    void RemovePurchaseItem(int purchaseItemId, int detailId);
    decimal CalculateTotal(int purchaseId);
    void CompletePurchase(int purchaseId, int branchId, int userId);
    void CancelPurchase(int purchaseId);
    Purchase GetPurchaseById(int id);
    List<Purchase> GetAllPurchases();
    List<Purchase> GetPurchasesBySupplier(int supplierId);
    List<Purchase> GetPurchasesByBranch(int branchId);
}