using EmployeeImport.Mvc.Models;
using EmployeeImport.Mvc.Service.EmployeeService;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeImport.Mvc.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _service;
        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Import(IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                int count = await _service.ImportEmployeesAsync(file);
                TempData["Message"] = $"{count} rows imported successfully.";
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Index(string search = "", string sort = "LastName", bool asc = true)
        {
            var employees = await _service.GetAllAsync(search, sort, asc);
            return View(employees);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Employee employee)
        {
            if (ModelState.IsValid)
            {
                await _service.UpdateEmployeeAsync(employee);
                return RedirectToAction("Index");
            }
            return View(employee);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _service.GetByIdAsync(id);
            if (employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }
    }
}
