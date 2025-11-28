using System.Collections.Generic;

namespace Lab0.Models
{
    public interface IEmployeeService
    {
        List<EmployeeModel> GetEmployees();
        EmployeeModel GetEmployeeById(int id);
        void AddEmployee(EmployeeModel employee);
        void UpdateEmployee(EmployeeModel employee);
        void DeleteEmployee(int id);
    }
}