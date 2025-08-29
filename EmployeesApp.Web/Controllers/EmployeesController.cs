using EmployeesApp.Web.Models;
using EmployeesApp.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeesApp.Web.Controllers
{
    public class EmployeesController : Controller
    {
        static EmployeeService service = new EmployeeService();

        [HttpGet("")]
        public IActionResult Index()
        {
            var model = service.GetAll();

            return View(model);
        }

        [HttpGet("create")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost("create")]
        public IActionResult Create(Employee employee)
        {
            if (!ModelState.IsValid)
                return View();

            service.Add(employee);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("details/{id}")]
        public IActionResult Details(int id)
        {
            var model = service.GetById(id);
            return View(model);
        }

        [HttpGet("clockInOut")]
        public IActionResult ClockInOut()
        {
            var model = service.GetAll();
            return View(model);
        }

        [HttpGet("changeClockedInStatus/{id}")]
        public IActionResult ChangeClockedInStatus(int id)
        {
            service.ChangeClockedInStatus(id);
            return RedirectToAction(nameof(ClockInOut));
        }
    }
}
