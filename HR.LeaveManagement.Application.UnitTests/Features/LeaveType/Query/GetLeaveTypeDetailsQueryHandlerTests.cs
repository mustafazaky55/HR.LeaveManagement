using AutoMapper;
using HR.LeaveManagement.Application.Contracts.Persistence;
using HR.LeaveManagement.Application.Exceptions;
using HR.LeaveManagement.Application.Features.LeaveType.Queries.GetLeaveTypeDetials;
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
    public class GetLeaveTypeDetailsQueryHandlerTests
    {
        private Mock<ILeaveTypeRepository> _mock;
        private IMapper _mapper;
        private GetLeaveTypeDetailsQueryHandler _handler;

        public GetLeaveTypeDetailsQueryHandlerTests()
        {
            _mock = MockLeaveTypeRepository.GetMock();
            var cfg = new MapperConfiguration(c => c.AddMaps(typeof(LeaveTypeProfile).Assembly),
                NullLoggerFactory.Instance);

            _mapper = cfg.CreateMapper();

            _handler = new GetLeaveTypeDetailsQueryHandler(_mapper, _mock.Object);
        }

        [Fact]
        public async Task Get_ReturnsLeaveTypeDetail_Test()
        {
            var result = await _handler.Handle(new GetLeaveTypeDetailsQuery(3), CancellationToken.None);

            result.ShouldBeOfType<LeaveTypeDetailsDTO>();
            result.ShouldNotBeNull();

        }

        [Fact]
        public async Task Get_ThrowNotFoundException_TestAsync() {

            await Should.ThrowAsync<NotFoundException>(() => 
            _handler.Handle(new GetLeaveTypeDetailsQuery(4), CancellationToken.None));
        }
    }
}
