using System.ComponentModel.DataAnnotations;
using System.ComponentModel;


namespace MVCWebShop.Database
{
    public class CoffeeSort
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

       
        [StringLength(100)]
        public string Origin { get; set; }

        [StringLength(50)]
        [Display(Name = "Roast Level")]
        public string RoastLevel { get; set; }

        [StringLength(500)]
        [Display(Name = "Flavor Notes")]
        public string FlavorNotes { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        [Display(Name = "Price per kg")]
        public decimal PricePerKg { get; set; }

        
        public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();

    }
}
