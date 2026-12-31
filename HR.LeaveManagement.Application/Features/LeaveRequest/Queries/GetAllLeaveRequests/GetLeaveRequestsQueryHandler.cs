using AutoMapper;
using HR.LeaveManagement.Application.Contracts.Persistence;
using MediatR;

namespace HR.LeaveManagement.Application.Features.LeaveRequest.Queries.GetAllLeaveRequests
{
    public class GetLeaveRequestsQueryHandler : IRequestHandler<GetLeaveRequestsQuery
        , List<LeaveRequestDto>>
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly IMapper _mapper;

        public GetLeaveRequestsQueryHandler(ILeaveRequestRepository leaveRequestRepository, IMapper mapper)
        {
            this._leaveRequestRepository = leaveRequestRepository;
            this._mapper = mapper;
        }
        public async Task<List<LeaveRequestDto>> Handle(GetLeaveRequestsQuery request,
            CancellationToken cancellationToken)
        {
          var response =  _mapper.Map<List<LeaveRequestDto>>(
              await _leaveRequestRepository.GetLeaveRequestsWithDetails());
         
            return response;
        }
    }
}
