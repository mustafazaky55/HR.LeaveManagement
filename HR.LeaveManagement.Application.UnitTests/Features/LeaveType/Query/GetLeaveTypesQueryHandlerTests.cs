using AutoMapper;
using HR.LeaveManagement.Application.Contracts.Logging;
using HR.LeaveManagement.Application.Contracts.Persistence;
using HR.LeaveManagement.Application.Features.LeaveType.Queries.GetAllLeaveTypes;
using HR.LeaveManagement.Application.Mapping;
using HR.LeaveManagement.Application.UnitTests.Mocks;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.UnitTests.Features.LeaveType.Query
{
    public class GetLeaveTypesQueryHandlerTests
    {
        private Mock<ILeaveTypeRepository> _mock;
        private IMapper _mapper;
        private readonly Mock<IAppLogger<GetLeaveTypesQueryHandler>> _mockAppLogger;
        private readonly GetLeaveTypesQueryHandler _handler;

        public GetLeaveTypesQueryHandlerTests()
        {
            _mock = MockLeaveTypeRepository.GetMock();
            var config = new MapperConfiguration(cfg => cfg.AddMaps(typeof(LeaveTypeProfile).Assembly) ,
                NullLoggerFactory.Instance);

            _mapper = config.CreateMapper();

            _mockAppLogger = new Mock<IAppLogger<GetLeaveTypesQueryHandler>>();

            _handler = new GetLeaveTypesQueryHandler(_mapper , _mock.Object  , _mockAppLogger.Object);
        }

        [Fact]
        public async Task GetLeaveTypeListTest()
        {
            var result = await _handler.Handle(new GetLeaveTypesQuery() , CancellationToken.None);

            result.ShouldBeOfType<List<LeaveTypeDto>>();
            result.Count.ShouldBe(3);
        }
    }
}
