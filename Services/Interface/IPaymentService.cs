using project.Models;
namespace project.Services.Interface;
public interface IPaymentService
{
    List<Payment> GetAllPayments();
    Payment GetPaymentById(int id);
    void AddPayment(Payment payment);
    void DeletePayment(int id);
}
