using System.Collections.Generic;
using System.Linq;

namespace Lab0.Models
{
    public class EmployeeDbService : IEmployeeService
    {
        private readonly AppDbContext _context;

        public EmployeeDbService(AppDbContext context)
        {
            _context = context;
        }

        public List<EmployeeModel> GetEmployees()
        {
            return _context.Employees.ToList();
        }

        public EmployeeModel GetEmployeeById(int id)
        {
            return _context.Employees.FirstOrDefault(e => e.Id == id);
        }

        public void AddEmployee(EmployeeModel employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();
        }

        public void UpdateEmployee(EmployeeModel employee)
        {
            _context.Employees.Update(employee);
            _context.SaveChanges();
        }

        public void DeleteEmployee(int id)
        {
            var emp = _context.Employees.FirstOrDefault(e => e.Id == id);
            if (emp != null)
            {
                _context.Employees.Remove(emp);
                _context.SaveChanges();
            }
        }
    }
}