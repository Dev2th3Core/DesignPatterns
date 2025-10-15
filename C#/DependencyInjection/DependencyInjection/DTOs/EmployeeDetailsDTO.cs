using System;

namespace DependencyInjection.DTOs
{
    public class EmployeeDetailsDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid? ManagerId { get; set; }
        public string EmployeeType { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime DateOfJoining { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
    }
}