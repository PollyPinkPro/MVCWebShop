using MVCWebShop.Database;
using MVCWebShop.Models;

namespace MVCWebShop.Services
{
    public interface ICoffeeService
    {
        string AddCoffee(CoffeeSort coffeesort);
        string RemoveCoffee(CoffeeSort coffeesort);
        string UpdateCoffee(CoffeeSort coffeesort);
        CoffeeSort? GetCoffeeById(int id);
        List<CoffeeSort> GetCoffeeList(string name);
    }
}
