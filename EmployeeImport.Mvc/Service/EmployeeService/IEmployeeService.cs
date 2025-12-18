using EmployeeImport.Mvc.Models;

namespace EmployeeImport.Mvc.Service.EmployeeService
{
    public interface IEmployeeService
    {
        Task<int> ImportEmployeesAsync(IFormFile file);
        Task<IEnumerable<Employee>> GetAllAsync(string search = null, string sort = "LastName", bool asc = true);
        Task UpdateEmployeeAsync(Employee employee);
        Task<Employee> GetByIdAsync(int id);
    }
}