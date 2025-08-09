using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PRELIM_LAB3_BSIT31A1_KEITHANGELO_NOLASCO.Models;

namespace PRELIM_LAB3_BSIT31A1_KEITHANGELO_NOLASCO.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var customers = new List<Customer>
            {
                new Customer
                {
                    FirstName = "Alexa",
                    MiddleName = "C.",
                    LastName = "Climaco",
                    BirthDay = new DateTime(2005, 8, 9), 
                    CustomerId = 1001
                },
                new VipCustomer
                {
                    FirstName = "Keith Angelo",
                    MiddleName = "R.",
                    LastName = "Nolasco",
                    BirthDay = new DateTime(2005, 2, 15),
                    CustomerId = 2001,
                    IsVip = true
                },
                new VipCustomer
                {
                    FirstName = "Lorenzo Lei",
                    MiddleName = "G.",
                    LastName = "Raquem",
                    BirthDay = new DateTime(2005, 2, 15),
                    CustomerId = 2002,
                    IsVip = true
                },
                new Customer
                {
                    FirstName = "Alexa Mei",
                    MiddleName = "A.",
                    LastName = "Ardeza",
                    BirthDay = new DateTime(2005, 1, 8),
                    CustomerId = 1002
                },
                new Customer
                {
                    FirstName = "Ian",
                    MiddleName = "B.",
                    LastName = "Corpuz",
                    BirthDay = new DateTime(2005, 8, 25),
                    CustomerId = 1003
                }
            };

            ViewBag.CustomerList = customers;
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
