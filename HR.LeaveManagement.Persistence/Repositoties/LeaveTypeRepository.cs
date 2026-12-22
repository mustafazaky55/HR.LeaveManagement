using HR.LeaveManagement.Application.Contracts.Persistence;
using HR.LeaveManagement.Persistence.DatabaseContext;
using HR.LeaveManagment.Domain;
using Microsoft.EntityFrameworkCore;

namespace HR.LeaveManagement.Persistence.Repositoties;

public class LeaveTypeRepository : GenericRepository<LeaveType> , ILeaveTypeRepository
{
    public LeaveTypeRepository(HrDatabaseContext context) : base(context)
    {
    }
    public async Task<bool> IsLeaveTypeUnique(string name)
    {
        return !(await _context.LeaveTypes.AnyAsync(t => t.Name == name));
    }
}

