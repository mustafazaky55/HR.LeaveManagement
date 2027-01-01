using HR.LeaveManagement.Application.Contracts.Persistence;
using HR.LeaveManagment.Domain;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.UnitTests.Mocks
{
    public static class MockLeaveTypeRepository
    {
        public static Mock<ILeaveTypeRepository> GetMock()
        {
            var mock = new Mock<ILeaveTypeRepository>();

            var leaveTypes = new List<LeaveType>()
            {
                new() { Id = 1, Name = "Vacation", DefaultDayes = 10 },
                new() { Id = 2, Name = "Sick", DefaultDayes = 5 },
                new() { Id = 3, Name = "Maternity", DefaultDayes = 90 }
            };

            mock.Setup(r => r.GetAsync()).ReturnsAsync(leaveTypes);

            mock.Setup(r => r.CreateAsync(It.IsAny<LeaveType>())).Returns((LeaveType lt) =>
            {
                lt.Id = leaveTypes.Max(i => i.Id) + 1;
                leaveTypes.Add(lt);
                return Task.CompletedTask;
            });

            mock.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((int id) => leaveTypes.FirstOrDefault(i => i.Id == id));

            return mock;
        }
    }
}
