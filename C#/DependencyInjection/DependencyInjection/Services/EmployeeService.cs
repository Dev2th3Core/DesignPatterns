using DependencyInjection.DTOs;
using DependencyInjection.Models;
using DependencyInjection.Repository;

namespace DependencyInjection.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly ILogger<EmployeeService> _logger;
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(ILogger<EmployeeService> logger, IEmployeeRepository employeeRepository)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _employeeRepository = employeeRepository;
        }

        public Employee AddEmployee(CreateEmployeeDTO createEmployeeDTO)
        {
            Employee employee;

            employee = createEmployeeDTO.EmployeeType switch
            {
                "Permanent" => new PermanentEmployee(createEmployeeDTO.Name, new PermanentEmployeeLeaveBalance(), createEmployeeDTO.Email, createEmployeeDTO.PhoneNumber, createEmployeeDTO.DateOfJoining, createEmployeeDTO.Department, createEmployeeDTO.Designation),
                "Contract" => new ContractEmployee(createEmployeeDTO.Name, new ContractEmployeeLeaveBalance(), createEmployeeDTO.Email, createEmployeeDTO.PhoneNumber, createEmployeeDTO.DateOfJoining, createEmployeeDTO.Department, createEmployeeDTO.Designation),
                "Intern" => new InternEmployee(createEmployeeDTO.Name, new InternEmployeeLeaveBalance(), createEmployeeDTO.Email, createEmployeeDTO.PhoneNumber, createEmployeeDTO.DateOfJoining, createEmployeeDTO.Department, createEmployeeDTO.Designation),
                _ => throw new NotImplementedException()
            };

            if (createEmployeeDTO.ManagerId != Guid.Empty)
            {
                employee.ManagerId = createEmployeeDTO.ManagerId;
            }

            return _employeeRepository.AddEmployee(employee);
        }

        public void DeleteEmployee(Guid id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Employee> GetAllEmployees(EmployeeQueryParameters parameters)
        {
            return _employeeRepository.GetAllEmployees(parameters);
        }

        public Employee GetEmployeeById(Guid id)
        {
            return _employeeRepository.GetEmployeeById(id);
        }

        public void UpdateEmployee(Employee employee)
        {
            throw new NotImplementedException();
        }
    }
}
