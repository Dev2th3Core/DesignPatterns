namespace DependencyInjection.Models
{
    class InternEmployee : Employee
    {
        public InternEmployee(string name, LeaveBalance leaveBalance, string email = "", string phoneNumber = "", DateTime dateOfJoining = new DateTime(), string department = "", string designation = "")
            : base(name, leaveBalance, email, phoneNumber, dateOfJoining, department, designation)
        {
        }

        public override void DisplayDetails()
        {
            Console.WriteLine($"[Intern] ID: {Id}, Name: {Name}");
        }
    }
}
