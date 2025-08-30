using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MVCWebShop.Database
{
    public class Customer
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Company Name")]
        [StringLength(100)]
        public string CompanyName { get; set; } = string.Empty;

        [Required]
        [Display(Name = " VAT Number")]
        [StringLength(20)]
        public string VATNumber { get; set; }

        [Required]
        [Display(Name = "Contact Name")]
        [StringLength(50)]
        public string ContactName { get; set; }

        [Required]
        [DataType(DataType.EmailAddress)]
        [StringLength(100)]
        public string Email { get; set; }

        [Required]
        [StringLength(200)]
        [DataType(DataType.PhoneNumber)]
        public string Phone { get; set; }

        [Required]
        [StringLength(300)]
        public string Address { get; set; }


        public virtual ICollection<CoffeeSort> CoffeeSorts { get; set; } = new List<CoffeeSort>(); //Creating relationship

       


    }
}
