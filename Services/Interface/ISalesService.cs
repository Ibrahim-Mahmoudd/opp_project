using project.Models;
using project.Data;
using project.Services.Interface;
namespace project.Services.Interface;

public interface ISalesService
{
        void createsales(Sale s);
        void AddSaleItem(Sale_Detail s);
        void RemoveSaleItem(int id, int saleId);
        void CalculateLineItemTotal(int saleDetailId);
        void calculateTotal(int saleId);
        void cancelSale(int saleId);
        void completeSale(int saleId);
        Sale GetSaleById(int saleId);
        List<Sale> GetAllSales();
        List<Sale> GetSalesByBranch(int branchId);
        List<Sale> GetSalesByDateRange(DateOnly startDate, DateOnly endDate);


}
