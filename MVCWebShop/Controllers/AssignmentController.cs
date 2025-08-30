using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCWebShop.Database;
//using MVCWebShop.Migrations;
using MVCWebShop.Models;
using MVCWebShop.Services;



namespace MVCWebShop.Controllers
{
    public class AssignmentController : Controller
    {
        private readonly ICustomerService _customerService; 

        private readonly ICoffeeService _coffeeService;

        private readonly CoffeeDbContext _context;

        public AssignmentController(ICustomerService customerService, ICoffeeService coffeeService, CoffeeDbContext context)
        {
            _customerService = customerService;
            _coffeeService = coffeeService;
            _context = context;
            
        }
        public ActionResult Index()
        {
            return View();
        }

        public IActionResult CreateNewProduct()
        {
           
            return View();
        }

        [HttpPost]


        public IActionResult CreateNewProduct(CoffeeSort newCoffeeSort)
        {          
                if (ModelState.IsValid)
                {
                    // Check if coffee sort already exists by Id
                    var existingCoffeeSort = _coffeeService.GetCoffeeById(newCoffeeSort.Id);
                    ViewBag.Message = existingCoffeeSort == null ? _coffeeService.AddCoffee(newCoffeeSort) : "Coffee Sort with this Id already exists.";


                    return RedirectToAction("Index", "Assignment");
                }

                return View(newCoffeeSort);
        }

        public IActionResult CreateNewCustomer()
        {
            
            return View();
        }

        [HttpPost]

        public IActionResult CreateNewCustomer(Customer newCustomer)
        {
            if (ModelState.IsValid)
            {
                // Check if customer already exists by VAT number
                var existingCustomer = _customerService.GetCustomerByID(newCustomer.Id);
                ViewBag.Message = existingCustomer == null? _customerService.AddCustomer(newCustomer): "Customer with this Id already exists.";
                

                return RedirectToAction("Index", "Assignment");
            }

            return View(newCustomer);
        }

        public IActionResult ShowAllProductsAndCustomers() //Using View Models 
        {
            var coffeeSorts = _context.CoffeeSorts
                .OrderBy(cs => cs.Name)
                .ToList();
            var customers = _context.Customers
                .OrderBy(c => c.CompanyName)
                .ToList();
            CoffeeSortsCustomersViewModels obj = new CoffeeSortsCustomersViewModels();
            obj.CoffeeSorts = coffeeSorts;
            obj.Customers = customers;


            return View(obj);
        }

        public IActionResult DeleteProduct(int id)
        {
            var coffeeSort=_coffeeService.GetCoffeeById(id);
            if (coffeeSort == null)
            {
                return NotFound();
            }
            var result = _coffeeService.RemoveCoffee(coffeeSort);
            ViewBag.Message = result;
            return RedirectToAction("ShowAllProductsAndCustomers");
        }

        [HttpPost]
        public IActionResult DeleteProduct(CoffeeSort coffeeSort)
        {
            var result = _coffeeService.RemoveCoffee(coffeeSort);
            ViewBag.Message = result;
            return RedirectToAction("ShowAllProductsAndCustomers");
            
        }
        



    }
}
