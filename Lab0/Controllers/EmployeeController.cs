using Microsoft.AspNetCore.Mvc;
using Lab0.Models;

namespace Lab0.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _service;

        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            return View(_service.GetEmployees());
        }

        public IActionResult Details(int id)
        {
            var emp = _service.GetEmployeeById(id);
            return emp == null ? NotFound() : View(emp);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(EmployeeModel employee)
        {
            if (!ModelState.IsValid)
                return View(employee);

            _service.AddEmployee(employee);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var emp = _service.GetEmployeeById(id);
            return emp == null ? NotFound() : View(emp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(EmployeeModel employee)
        {
            if (!ModelState.IsValid)
                return View(employee);

            _service.UpdateEmployee(employee);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var emp = _service.GetEmployeeById(id);
            return emp == null ? NotFound() : View(emp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _service.DeleteEmployee(id);
            return RedirectToAction(nameof(Index));
        }
    }
}