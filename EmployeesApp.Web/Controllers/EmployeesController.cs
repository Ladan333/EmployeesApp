using EmployeesApp.Web.Models;
using EmployeesApp.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeesApp.Web.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly EmployeeService _employeeService;

        //static EmployeeService service = new EmployeeService();

        public EmployeesController(EmployeeService employeeService1)
        {
            _employeeService = employeeService1;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            var model = _employeeService.GetAll();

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

            _employeeService.Add(employee);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("details/{id}")]
        public IActionResult Details(int id)
        {
            var model = _employeeService.GetById(id);
            return View(model);
        }

        [HttpGet("clockInOut")]
        public IActionResult ClockInOut()
        {
            var model = _employeeService.GetAll();
            return View(model);
        }

        [HttpGet("changeClockedInStatus/{id}")]
        public IActionResult ChangeClockedInStatus(int id)
        {
            _employeeService.ChangeClockedInStatus(id);
            return RedirectToAction(nameof(ClockInOut));
        }
    }
}
