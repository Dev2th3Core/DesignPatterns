using System.Text.Json.Serialization;

namespace DependencyInjection.Models
{
    public abstract class Employee
    {
        private Guid _id;
        private string _name;
        private Guid? _managerId;

        public Guid Id
        {
            get => _id;
            set
            {
                if (value == Guid.Empty)
                    throw new ArgumentException("ID must be a non-empty GUID.");
                _id = value;
            }
        }

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name cannot be empty.");
                _name = value;
            }
        }

        public Guid? ManagerId
        {
            get => _managerId;
            set
            {
                if (value == Guid.Empty)
                    throw new ArgumentException("Manager ID must be a non-empty GUID.");
                _managerId = value;
            }
        }

        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime DateOfJoining { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }

        public LeaveBalance LeaveBalance { get; set; }

        [JsonConstructor]
        protected Employee(string name, LeaveBalance leaveBalance, string email = "", string phoneNumber = "", DateTime dateOfJoining = new DateTime(), string department = "", string designation = "")
        {
            Id = Guid.NewGuid();
            Name = name;
            LeaveBalance = leaveBalance;
            Email = email;
            PhoneNumber = phoneNumber;
            DateOfJoining = dateOfJoining;
            Department = department;
            Designation = designation;
        }

        public abstract void DisplayDetails();
    }
}
