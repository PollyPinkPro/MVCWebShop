using MVCWebShop.Database;
using MVCWebShop.Models;



namespace MVCWebShop.Services
{
    public class CustomerService : ICustomerService
    {

        private readonly CoffeeDbContext _context;// Database context 

        public CustomerService(CoffeeDbContext context) /// Constructor to inject the database context
        {
            _context = context;
        }

        public string AddCustomer(Customer customer)
        {
            try
            {
                _context.Customers.Add(customer);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                return $"Error adding customer:{ex.Message}";
            }
            return "Customer successfully added.";

        }
        public string RemoveCustomer(Customer customer) // Extra view? 
        {
            try
            {
                _context.Customers.Remove(customer);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                return $"Error removing Customer:{ex.Message}";
            }
            return "Customer removed.";
        }
        public string UpdateCustomer(Customer customer)
        {
            try
            {
                _context.Customers.Update(customer);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                return $"Error removing Customer:{ex.Message}";
            }
            return "Customer updated";
        }
    
        public Customer? GetCustomerByID(int id)
        {
            return _context.Customers.Find(id);
        }

        public List<Customer> ShowAllCustomers(string companyname)
        {
            return ShowAllCustomers(companyname).ToList();
        }








    }

}