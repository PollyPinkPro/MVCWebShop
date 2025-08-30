using MVCWebShop.Database;
using MVCWebShop.Models;



namespace MVCWebShop.Services
{
    public interface ICustomerService
    {
        
        string AddCustomer(Customer customer);
        string RemoveCustomer(Customer customer);
        string UpdateCustomer(Customer customer);

        Customer? GetCustomerByID(int id);

        List<Customer> ShowAllCustomers(string name);






    }
}
