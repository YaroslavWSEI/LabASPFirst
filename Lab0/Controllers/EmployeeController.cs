using Microsoft.AspNetCore.Mvc;
using Lab0.Models;
using System.Collections.Generic;
using System.Linq;

namespace Lab0.Controllers
{
    public class EmployeeController : Controller
    {
        private static readonly Dictionary<int, EmployeeModel> _employees = new();
        private static int _nextId = 1;

        public IActionResult Index()
        {
            return View(_employees.Values.ToList());
        }

        public IActionResult Details(int id)
        {
            if (!_employees.ContainsKey(id))
                return NotFound();

            return View(_employees[id]);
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

            employee.Id = _nextId++;
            _employees[employee.Id] = employee;
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            if (!_employees.ContainsKey(id))
                return NotFound();

            return View(_employees[id]);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(EmployeeModel employee)
        {
            if (!ModelState.IsValid)
                return View(employee);

            _employees[employee.Id] = employee;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (_employees.ContainsKey(id))
            {
                _employees.Remove(id);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}