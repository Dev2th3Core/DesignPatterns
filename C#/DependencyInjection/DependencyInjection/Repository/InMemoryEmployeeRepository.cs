using DependencyInjection.DTOs;
using DependencyInjection.Models;
using System.IO;
using System.Text.Json;

namespace DependencyInjection.Repository
{
    public class InMemoryEmployeeRepository : IEmployeeRepository
    {
        private readonly List<Employee> _employees = new();

        public InMemoryEmployeeRepository()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Repository", "employees.json");
            var jsonString = File.ReadAllText(path);

            using (JsonDocument doc = JsonDocument.Parse(jsonString))
            {
                foreach (JsonElement element in doc.RootElement.EnumerateArray())
                {
                    var employeeType = element.GetProperty("EmployeeType").GetString();
                    Employee employee = null;

                    var name = element.GetProperty("Name").GetString();
                    var email = element.GetProperty("Email").GetString();
                    var phone = element.GetProperty("PhoneNumber").GetString();
                    var doj = element.GetProperty("DateOfJoining").GetDateTime();
                    var department = element.GetProperty("Department").GetString();
                    var designation = element.GetProperty("Designation").GetString();
                    var managerId = element.TryGetProperty("ManagerId", out var managerIdElement) && managerIdElement.ValueKind != JsonValueKind.Null ? managerIdElement.GetGuid() : (Guid?)null;


                    switch (employeeType)
                    {
                        case "Permanent":
                            employee = new PermanentEmployee(name, new PermanentEmployeeLeaveBalance(), email, phone, doj, department, designation);
                            break;
                        case "Contract":
                            employee = new ContractEmployee(name, new ContractEmployeeLeaveBalance(), email, phone, doj, department, designation);
                            break;
                        case "Intern":
                            employee = new InternEmployee(name, new InternEmployeeLeaveBalance(), email, phone, doj, department, designation);
                            break;
                    }

                    if (employee != null)
                    {
                        employee.Id = element.GetProperty("Id").GetGuid();
                        employee.ManagerId = managerId;
                        _employees.Add(employee);
                    }
                }
            }
        }

        public Employee AddEmployee(Employee employee)
        {
            if(_employees.Contains(employee))
            {
                throw new InvalidOperationException("Employee already exists.");
            }
            else
            {
                _employees.Add(employee);
            }
            return employee;
        }

        public void DeleteEmployee(Guid id)
        {
            if (!_employees.Any(e => e.Id == id))
            {
                throw new InvalidOperationException("Employee not found.");
            }
            else
            {
                _employees.RemoveAll(e => e.Id == id);
            }
        }

        public IEnumerable<Employee> GetAllEmployees(EmployeeQueryParameters parameters)
        {
            IEnumerable<Employee> employees = _employees;

            if (!string.IsNullOrWhiteSpace(parameters.Name))
            {
                employees = employees.Where(e => e.Name.Contains(parameters.Name, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(parameters.Email))
            {
                employees = employees.Where(e => e.Email.Equals(parameters.Email, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(parameters.PhoneNumber))
            {
                employees = employees.Where(e => e.PhoneNumber.Equals(parameters.PhoneNumber, StringComparison.OrdinalIgnoreCase));
            }

            if (parameters.ManagerId != null)
            {
                employees = employees.Where(e => e.ManagerId.Equals(parameters.ManagerId));
            }

            if (!string.IsNullOrWhiteSpace(parameters.Department))
            {
                employees = employees.Where(e => e.Department.Equals(parameters.Department, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(parameters.Designation))
            {
                employees = employees.Where(e => e.Designation.Equals(parameters.Designation, StringComparison.OrdinalIgnoreCase));
            }

            return employees.Skip((parameters.PageNumber - 1) * parameters.PageSize).Take(parameters.PageSize);
        }

        public Employee? GetEmployeeById(Guid id)
        {
            return _employees.FirstOrDefault(e => e.Id == id);
        }

        public void UpdateEmployee(Employee employee)
        {
            var existingEmployee = _employees.FirstOrDefault(e => e.Id == employee.Id);
            if (existingEmployee != null)
            {
                existingEmployee.Name = employee.Name;
                existingEmployee.ManagerId = employee.ManagerId;
                existingEmployee.LeaveBalance = employee.LeaveBalance;
            }
            else
            {
                throw new InvalidOperationException("Employee not found.");
            }
        }
    }
}
