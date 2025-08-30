//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using MVCWebShop.Services;

//namespace MVCWebShop.Controllers
//{
//    public class TestController : Controller
//    {
//        private readonly ICustomerService _customerService;

//        private readonly ICoffeeService _coffeeService;

//        public TestController(ICustomerService customerService, ICoffeeService coffeeService)
//        {
//            _customerService = customerService;
//            _coffeeService = coffeeService;
//        }
//        // GET: TestController
//        public ActionResult Index()
//        {
//            return View();
//        }

//        // GET: TestController/Details/5
//        public ActionResult Details(int id)
//        {
//            return View();
//        }

//        // GET: TestController/Create
//        public ActionResult Create()
//        {
//            return View();
//        }

//        // POST: TestController/Create
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public ActionResult Create(IFormCollection collection)
//        {
//            try
//            {
//                return RedirectToAction(nameof(Index));
//            }
//            catch
//            {
//                return View();
//            }
//        }

//        // GET: TestController/Edit/5
//        public ActionResult Edit(int id)
//        {
//            return View();
//        }

//        // POST: TestController/Edit/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public ActionResult Edit(int id, IFormCollection collection)
//        {
//            try
//            {
//                return RedirectToAction(nameof(Index));
//            }
//            catch
//            {
//                return View();
//            }
//        }

//        // GET: TestController/Delete/5
//        public ActionResult Delete(int id)
//        {
//            return View();
//        }

//        // POST: TestController/Delete/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public ActionResult Delete(int id, IFormCollection collection)
//        {
//            try
//            {
//                return RedirectToAction(nameof(Index));
//            }
//            catch
//            {
//                return View();
//            }
//        }

//        // GET: TestController/Details/5
//        public ActionResult ShowAllCoffeeSorts(int id)
//        {
//            return View();
//        }

//        // GET: TestController/Create
//        public ActionResult CreateNewCustomer()
//        {
//            return View();
//        }

//        // POST: TestController/Create
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public ActionResult CreateNewCustomer(IFormCollection collection)
//        {
//            try
//            {
//                return RedirectToAction(nameof(Index));
//            }
//            catch
//            {
//                return View();
//            }
//        }

//        // GET: TestController/Edit/5
//        public ActionResult Edit(int id)
//        {
//            return View();
//        }

//        // POST: TestController/Edit/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public ActionResult Edit(int id, IFormCollection collection)
//        {
//            try
//            {
//                return RedirectToAction(nameof(Index));
//            }
//            catch
//            {
//                return View();
//            }
//        }

//        // GET: TestController/Delete/5
//        public ActionResult Delete(int id)
//        {
//            return View();
//        }

//        // POST: TestController/Delete/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public ActionResult Delete(int id, IFormCollection collection)
//        {
//            try
//            {
//                return RedirectToAction(nameof(Index));
//            }
//            catch
//            {
//                return View();
//            }
//        }

//    }
//}
