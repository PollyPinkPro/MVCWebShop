using Microsoft.EntityFrameworkCore;

namespace MVCWebShop.Database
{
    public class CoffeeDbContext:DbContext
    {
        public CoffeeDbContext() 
        {
        
        }
        public CoffeeDbContext(DbContextOptions<CoffeeDbContext> options) : base(options) 
        {
        
        }
        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<CoffeeSort> CoffeeSorts { get; set; }
        

        

        
        




    }
}
