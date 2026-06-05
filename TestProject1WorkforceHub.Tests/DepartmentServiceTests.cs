using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using WorkforceHub.Core.Entities;
using WorkforceHub.Core.Interfaces;
using WorkforceHub.Infrastructure.Services;

namespace WorkforceHub.Tests
{
    [TestClass]
    public class DepartmentServiceTests
    {
        private Mock<IDepartmentRepository> _repositoryMock = null!;
        private DepartmentService _departmentService = null!;

        [TestInitialize]
        public void Setup()
        {
            _repositoryMock = new Mock<IDepartmentRepository>();
            _departmentService =
                new DepartmentService(_repositoryMock.Object);
        }

        [TestMethod]
        public async Task GetAllDepartments_ReturnsDepartmentList()
        {
            var departments = new List<Department>
            {
                new Department
                {
                    DepartmentId = 1,
                    DepartmentName = "IT"
                }
            };

            _repositoryMock
                .Setup(x => x.GetAllAsync())
                .ReturnsAsync(departments);

            var result =
                await _departmentService.GetAllDepartmentsAsync();

            Assert.AreEqual(1, result.Count());
        }
    }
}