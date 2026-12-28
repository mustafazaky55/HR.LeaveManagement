using AutoMapper;
using HR.LeaveManagement.Application.Contracts.Logging;
using HR.LeaveManagement.Application.Contracts.Persistence;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveType.Queries.GetAllLeaveTypes
{
    public class GetLeaveTypesQueryHandler : IRequestHandler<GetLeaveTypesQuery,
        List<LeaveTypeDto>>
    {
        private readonly IMapper _mapper;
        private readonly ILeaveTypeRepository _leaveTypeRepository;
        private readonly IAppLogger<GetLeaveTypesQueryHandler> appLogger;

        public GetLeaveTypesQueryHandler(IMapper mapper , ILeaveTypeRepository leaveTypeRepository , IAppLogger<GetLeaveTypesQueryHandler> appLogger)
        {
            this._mapper = mapper;
            this._leaveTypeRepository = leaveTypeRepository;
            this.appLogger = appLogger;
        }
        public async Task<List<LeaveTypeDto>> Handle(GetLeaveTypesQuery request, CancellationToken cancellationToken)
        {
            // query db
            var LeaveTypes = await _leaveTypeRepository.GetAsync();

            //convert
             var data = _mapper.Map<List<LeaveTypeDto>>(LeaveTypes);

            appLogger.LogInformation("Leave types were retrieved successfully");
            //return
            return data;
        }
    }
}
