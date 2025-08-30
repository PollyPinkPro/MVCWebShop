using MVCWebShop.Database;
using MVCWebShop.Models;

namespace MVCWebShop.Services
{
    public class CoffeeService : ICoffeeService
    {

        private readonly CoffeeDbContext _context;// Database context 

        public CoffeeService(CoffeeDbContext context) /// Constructor to inject the database context
        {
            _context = context;
        }
        public string AddCoffee(CoffeeSort coffeesort)
        {
            try
            {
                _context.CoffeeSorts.Add(coffeesort);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                return $"Error adding coffee sort:{ex.Message}";
            }
            return "Coffee sort successfully added.";
        }
        public string RemoveCoffee(CoffeeSort coffeesort) // Extra view? 
        {
            try
            {
                _context.CoffeeSorts.Remove(coffeesort);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                return $"Error removing coffee sort:{ex.Message}";
            }
            return "Coffee sort removed.";
        }

        public string UpdateCoffee(CoffeeSort coffeesort)
        {
            try
            {
                _context.CoffeeSorts.Update(coffeesort);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                return $"Error removing coffee sort:{ex.Message}";
            }
            return "Information updated";
        }

        public CoffeeSort? GetCoffeeById(int id)
        {
            return _context.CoffeeSorts.Find(id);
        }

        public List<CoffeeSort> GetCoffeeList(string name)
        {
            return GetCoffeeList(name).ToList();
        }

    }
}
