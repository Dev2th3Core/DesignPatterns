namespace DependencyInjection.Models
{
    public class ContractEmployee : Employee
    {
        public ContractEmployee(string name, LeaveBalance leaveBalance, string email = "", string phoneNumber = "", DateTime dateOfJoining = new DateTime(), string department = "", string designation = "")
            : base(name, leaveBalance, email, phoneNumber, dateOfJoining, department, designation)
        {
        }

        public override void DisplayDetails()
        {
            Console.WriteLine($"[Contract] ID: {Id}, Name: {Name}");
        }
    }
}
