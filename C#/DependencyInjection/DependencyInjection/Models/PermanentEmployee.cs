namespace DependencyInjection.Models
{
    public class PermanentEmployee : Employee
    {
        public PermanentEmployee(string name, LeaveBalance leaveBalance, string email = "", string phoneNumber = "", DateTime dateOfJoining = new DateTime(), string department = "", string designation = "")
            : base(name, leaveBalance, email, phoneNumber, dateOfJoining, department, designation)
        {
        }

        public override void DisplayDetails()
        {
            Console.WriteLine($"[Permanent] ID: {Id}, Name: {Name}");
        }
    }
}
