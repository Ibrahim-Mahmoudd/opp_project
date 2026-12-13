using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using project.Services.Interface;
namespace project.Services.Implementation;
public class PaymentService : IPaymentService
{
    private readonly PosDbContext db;
    public PaymentService(PosDbContext db)=>this.db=db;
    public List<Payment> GetAllPayments()=>db.Payments.AsNoTracking().ToList();
    public Payment GetPaymentById(int id)=>db.Payments.Find(id)??throw new Exception("Payment not found.");
    public void AddPayment(Payment payment)
    {
        if(!db.Sales.Any(s=>s.S_Id==payment.S_Id)) throw new Exception("Sale not found.");
        db.Payments.Add(payment); db.SaveChanges();
    }
    public void DeletePayment(int id)
    {
        var payment=db.Payments.Find(id)??throw new Exception("Payment not found.");
        db.Payments.Remove(payment); db.SaveChanges();
    }
}
