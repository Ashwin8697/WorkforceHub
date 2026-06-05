using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using WorkforceHub.Core.Entities;
using WorkforceHub.Core.Interfaces;
using WorkforceHub.Infrastructure.Services;

namespace WorkforceHub.Tests
{
    [TestClass]
    public class LeaveServiceTests
    {
        private Mock<ILeaveRepository> _repositoryMock = null!;
        private LeaveService _leaveService = null!;

        [TestInitialize]
        public void Setup()
        {
            _repositoryMock = new Mock<ILeaveRepository>();
            _leaveService =
                new LeaveService(_repositoryMock.Object);
        }

        [TestMethod]
        public async Task GetAllLeaves_ReturnsLeaveList()
        {
            var leaves = new List<Leave>
            {
                new Leave
                {
                    LeaveId = 1,
                    Status = "Pending"
                }
            };

            _repositoryMock
                .Setup(x => x.GetAllAsync())
                .ReturnsAsync(leaves);

            var result =
                await _leaveService.GetAllLeavesAsync();

            Assert.AreEqual(1, result.Count());
        }
    }
}