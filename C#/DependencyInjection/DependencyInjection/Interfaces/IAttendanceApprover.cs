using DependencyInjection.Models;

namespace DependencyInjection.Interfaces
{
    interface IAttendanceApprover
    {
        bool ApproveAttendance(Guid attendanceId, Employee manager, Employee subordinate, bool approveAttendance);
    }
}
