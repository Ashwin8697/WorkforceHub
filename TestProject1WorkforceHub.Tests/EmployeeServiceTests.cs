using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using WorkforceHub.Core.Entities;
using WorkforceHub.Core.Interfaces;
using WorkforceHub.Infrastructure.Services;

namespace WorkforceHub.Tests
{
    [TestClass]
    public class EmployeeServiceTests
    {
        private Mock<IEmployeeRepository> _repositoryMock = null!;
        private EmployeeService _employeeService = null!;

        [TestInitialize]
        public void Setup()
        {
            _repositoryMock = new Mock<IEmployeeRepository>();
            _employeeService = new EmployeeService(_repositoryMock.Object);
        }

        [TestMethod]
        public async Task GetAllEmployees_ReturnsEmployeeList()
        {
            var employees = new List<Employee>
            {
                new Employee
                {
                    EmployeeId = 1,
                    FirstName = "Ashwin"
                }
            };

            _repositoryMock
                .Setup(x => x.GetAllAsync())
                .ReturnsAsync(employees);

            var result =
                await _employeeService.GetAllEmployeesAsync();

            Assert.AreEqual(1, result.Count());
        }
    }
}