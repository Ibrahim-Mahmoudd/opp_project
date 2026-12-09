using project.Models;

namespace project.Services.Interface;

public interface ICustomerService
{
    void addCustomer(Customer c);
    void deleteCustomer(int id);
    void updateCustomer(int id , Customer c);
    Customer searchCustomer(int id);
    List<Customer> viewAllCustomers();
    List<Sale> getcustomersales(int customerId);

}
