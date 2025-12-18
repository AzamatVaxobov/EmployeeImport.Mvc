using CsvHelper;
using EmployeeImport.Mvc.Models;
using EmployeeImport.Mvc.Repository.EmployeeRepository;
using System.Globalization;

namespace EmployeeImport.Mvc.Service.EmployeeService
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repo;
        public EmployeeService(IEmployeeRepository repo)
        {
            _repo = repo;
        }
        public async Task<IEnumerable<Employee>> GetAllAsync(string search = null, string sort = "LastName", bool asc = true)
        {
            var employees = await _repo.GetAllAsync();
            if (!string.IsNullOrEmpty(search))
                employees = employees.Where(e => e.Surname.Contains(search) || e.Forenames.Contains(search));
            return employees;
        }

        public async Task<Employee> GetByIdAsync(int id)
        {
            var employee = await _repo.GetByIdAsync(id);
            return employee;
        }

        public async Task<int> ImportEmployeesAsync(IFormFile file)
        {
            using var reader = new StreamReader(file.OpenReadStream());
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            var employees = csv.GetRecords<Employee>().ToList();
            await _repo.AddRangeAsync(employees);
            await _repo.SaveAsync();
            return employees.Count;
        }

        public async Task UpdateEmployeeAsync(Employee employee)
        {
            await _repo.UpdateAsync(employee);
            await _repo.SaveAsync();
        }
    }

}
