using EmployeeImport.Mvc.Models;

namespace EmployeeImport.Mvc.Repository.EmployeeRepository
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<Employee>> GetAllAsync();
        Task<Employee> GetByIdAsync(int id);
        Task AddAsync(Employee employee);
        Task AddRangeAsync(IEnumerable<Employee> employees);
        Task UpdateAsync(Employee employee);
        Task DeleteAsync(int id);
        Task SaveAsync();
    }
}