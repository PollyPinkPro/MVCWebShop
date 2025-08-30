using MVCWebShop.Database;

namespace MVCWebShop.Models
{
    public class CoffeeSortsCustomersViewModels
    {
        public List<Customer> Customers {  get; set; } = new List<Customer>();

        public List<CoffeeSort> CoffeeSorts { get; set; } = new List<CoffeeSort>();

    }
}
