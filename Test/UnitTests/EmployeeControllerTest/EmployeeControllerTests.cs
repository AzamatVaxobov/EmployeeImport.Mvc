using EmployeeImport.Mvc.Controllers;
using EmployeeImport.Mvc.Models;
using EmployeeImport.Mvc.Service.EmployeeService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.UnitTests.EmployeeControllerTest
{
    public class EmployeeControllerTests
    {
        [Fact]
        public async Task Index_ReturnsViewWithEmployees()
        {
            // Arrange
            var mockService = new Mock<IEmployeeService>();
            var employees = new List<Employee>
        {
            new Employee { Id = 1, Forenames = "John", Surname = "Doe" }
        };
            mockService.Setup(s => s.GetAllAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>()))
                       .ReturnsAsync(employees);

            var controller = new EmployeeController(mockService.Object);

            // Act
            var result = await controller.Index();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal(employees, viewResult.Model);
        }

        [Fact]
        public async Task Edit_Get_ReturnsViewWithEmployee()
        {
            // Arrange
            var mockService = new Mock<IEmployeeService>();
            var employee = new Employee { Id = 1, Forenames = "John", Surname = "Doe" };
            mockService.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(employee);

            var controller = new EmployeeController(mockService.Object);

            // Act
            var result = await controller.Edit(1);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal(employee, viewResult.Model);
        }

        [Fact]
        public async Task Edit_Get_ReturnsNotFound_WhenEmployeeIsNull()
        {
            // Arrange
            var mockService = new Mock<IEmployeeService>();
            mockService.Setup(s => s.GetByIdAsync(1)).ReturnsAsync((Employee)null);

            var controller = new EmployeeController(mockService.Object);

            // Act
            var result = await controller.Edit(1);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Edit_Post_ValidModel_RedirectsToIndex()
        {
            // Arrange
            var mockService = new Mock<IEmployeeService>();
            var controller = new EmployeeController(mockService.Object);
            var employee = new Employee { Id = 1, Forenames = "John", Surname = "Doe" };

            // Act
            var result = await controller.Edit(employee);

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirect.ActionName);
            mockService.Verify(s => s.UpdateEmployeeAsync(employee), Times.Once);
        }

        [Fact]
        public async Task Edit_Post_InvalidModel_ReturnsView()
        {
            // Arrange
            var mockService = new Mock<IEmployeeService>();
            var controller = new EmployeeController(mockService.Object);
            controller.ModelState.AddModelError("Forenames", "Required");
            var employee = new Employee { Id = 1 };

            // Act
            var result = await controller.Edit(employee);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal(employee, viewResult.Model);
        }

        [Fact]
        public async Task Import_ValidFile_RedirectsToIndexAndSetsTempData()
        {
            // Arrange
            var mockService = new Mock<IEmployeeService>();
            mockService.Setup(s => s.ImportEmployeesAsync(It.IsAny<IFormFile>())).ReturnsAsync(2);

            var controller = new EmployeeController(mockService.Object);

            var tempData = new Mock<ITempDataDictionary>();
            controller.TempData = tempData.Object;

            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(f => f.Length).Returns(1);

            // Act
            var result = await controller.Import(fileMock.Object);

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirect.ActionName);
            tempData.VerifySet(t => t["Message"] = "2 rows imported successfully.");
        }
    }
}
