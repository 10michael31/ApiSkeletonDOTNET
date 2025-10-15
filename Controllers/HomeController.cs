using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SampleApp.Models;

namespace SampleApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly ExpensesDBContext _context;

        public HomeController(ILogger<HomeController> logger, ExpensesDBContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult expenseReport()
        {
            return View();
        }

        public IActionResult expenseReportFormSubmit(Expense model)
        {
            _context.Expenses.Add(model);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult CreateEditExpense()
        {
  
            return RedirectToAction("expenseReport");
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
