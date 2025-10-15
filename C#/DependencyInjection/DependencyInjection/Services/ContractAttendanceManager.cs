using DependencyInjection.Models;
using DependencyInjection.Repository;

namespace DependencyInjection.Services
{
    class ContractAttendanceManager : BaseAttendanceManager
    {
        public ContractAttendanceManager(IAttendanceRepository attendanceRepository) : base(attendanceRepository)
        {
        }

        public override bool Supports(Employee employee) => employee is ContractEmployee;
    }
}
