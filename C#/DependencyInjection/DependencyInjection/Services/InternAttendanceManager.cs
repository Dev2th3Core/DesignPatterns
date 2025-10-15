using DependencyInjection.Models;
using DependencyInjection.Repository;

namespace DependencyInjection.Services
{
    class InternAttendanceManager : BaseAttendanceManager
    {
        public InternAttendanceManager(IAttendanceRepository attendanceRepository) : base(attendanceRepository)
        {
        }

        public override bool Supports(Employee employee) => employee is InternEmployee;
    }
}
