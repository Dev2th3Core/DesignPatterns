using DependencyInjection.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DependencyInjection.DTOs
{
    public class CreateEmployeeDTO
    {
        [Required]
        public required string Name { get; set; }
        public Guid ManagerId { get; set; }
        [Required]
        public string EmployeeType { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime DateOfJoining { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
    }
}
