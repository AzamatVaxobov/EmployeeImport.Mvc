using EmployeeImport.Mvc.Data;
using EmployeeImport.Mvc.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeImport.Mvc.Repository.EmployeeRepository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;
        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Employee>> GetAllAsync()
        {
            return await _context.Employees.OrderBy(static e => e.Surname).ToListAsync();
        }

        public async Task<Employee> GetByIdAsync(int id)
        {
            return await _context.Employees.FindAsync(id);
        }

        public async Task AddAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);
        }

        public async Task AddRangeAsync(IEnumerable<Employee> employees)
        {
            await _context.Employees.AddRangeAsync(employees);
        }

        public async Task UpdateAsync(Employee employee)
        {
            var existing = await _context.Employees.FindAsync(employee.Id);
            if (existing != null)
            {
                existing.PayrollNumber = employee.PayrollNumber;
                existing.Forenames = employee.Forenames;
                existing.Surname = employee.Surname;
                existing.DateOfBirth = employee.DateOfBirth;
                existing.Telephone = employee.Telephone;
                existing.Mobile = employee.Mobile;
                existing.Address = employee.Address;
                existing.Address2 = employee.Address2;
                existing.Postcode = employee.Postcode;
                existing.EmailHome = employee.EmailHome;
                existing.StartDate = employee.StartDate;
            }
        }

        public async Task DeleteAsync(int id)
        {
            var emp = await _context.Employees.FindAsync(id);
            if (emp != null)
            {
                _context.Employees.Remove(emp);
            }
        }

        public Task SaveAsync()
        {
            _context.SaveChanges();
            return Task.CompletedTask;
        }
    }
}
