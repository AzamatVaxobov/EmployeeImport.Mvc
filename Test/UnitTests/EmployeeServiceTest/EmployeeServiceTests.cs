using EmployeeImport.Mvc.Models;
using EmployeeImport.Mvc.Repository.EmployeeRepository;
using EmployeeImport.Mvc.Service.EmployeeService;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.UnitTests.EmployeeServiceTest
{
    public class EmployeeServiceTests
    {
        [Fact]
        public async Task GetAllAsync_ReturnsFilteredEmployees()
        {
            // Arrange
            var employees = new List<Employee>
        {
            new Employee { Id = 1, Forenames = "John", Surname = "Doe" },
            new Employee { Id = 2, Forenames = "Jane", Surname = "Smith" }
        };
            var mockRepo = new Mock<IEmployeeRepository>();
            mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(employees);

            var service = new EmployeeService(mockRepo.Object);

            // Act
            var result = await service.GetAllAsync("Doe");

            // Assert
            Assert.Single(result);
            Assert.Equal("Doe", result.First().Surname);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsEmployee()
        {
            // Arrange
            var employee = new Employee { Id = 1, Forenames = "John", Surname = "Doe" };
            var mockRepo = new Mock<IEmployeeRepository>();
            mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(employee);

            var service = new EmployeeService(mockRepo.Object);

            // Act
            var result = await service.GetByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("John", result.Forenames);
        }

        [Fact]
        public async Task UpdateEmployeeAsync_CallsRepoUpdateAndSave()
        {
            // Arrange
            var employee = new Employee { Id = 1, Forenames = "John", Surname = "Doe" };
            var mockRepo = new Mock<IEmployeeRepository>();
            var service = new EmployeeService(mockRepo.Object);

            // Act
            await service.UpdateEmployeeAsync(employee);

            // Assert
            mockRepo.Verify(r => r.UpdateAsync(employee), Times.Once);
            mockRepo.Verify(r => r.SaveAsync(), Times.Once);
        }

        [Fact]
        public async Task ImportEmployeesAsync_ValidCsv_AddsEmployeesAndReturnsCount()
        {
            // Arrange
            var csvContent = "PayrollNumber,Forenames,Surname,DateOfBirth,Telephone,Mobile,Address,Address2,Postcode,EmailHome,StartDate\n" +
                 "E001,John,Doe,1/1/1995,123456,987654,Street 1,,00001,john@example.com,1/1/2025\n" +
                 "E002,Jane,Smith,2/2/1990,654321,123456,Street 2,,00002,jane@example.com,2/2/2025\n";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(csvContent));
            var formFile = new Microsoft.AspNetCore.Http.FormFile(stream, 0, stream.Length, "file", "employees.csv");

            var mockRepo = new Mock<IEmployeeRepository>();
            mockRepo.Setup(r => r.AddRangeAsync(It.IsAny<IEnumerable<Employee>>()))
                    .Returns(Task.CompletedTask);
            mockRepo.Setup(r => r.SaveAsync())
                    .Returns(Task.CompletedTask);

            var service = new EmployeeService(mockRepo.Object);

            // Act
            var count = await service.ImportEmployeesAsync(formFile);

            // Assert
            Assert.Equal(2, count);
            mockRepo.Verify(r => r.AddRangeAsync(It.IsAny
    <IEnumerable<Employee>>()), Times.Once);
            mockRepo.Verify(r => r.SaveAsync(), Times.Once);
        }
    }
}
