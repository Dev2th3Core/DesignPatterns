using DependencyInjection.DTOs;
using DependencyInjection.Models;

namespace DependencyInjection.Services
{
    public interface IEmployeeService
    {
        /// <summary>
        /// Gets the employee by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Employee details.</returns>
        Employee GetEmployeeById(Guid id);
        /// <summary>
        /// Gets all employees.
        /// </summary>
        /// <returns>List of employees.</returns>
        IEnumerable<Employee> GetAllEmployees(EmployeeQueryParameters parameters);
        /// <summary>
        /// Adds a new employee.
        /// </summary>
        /// <param name="employee">The employee to add.</param>
        Employee AddEmployee(CreateEmployeeDTO employee);
        /// <summary>
        /// Updates an existing employee.
        /// </summary>
        /// <param name="employee">The employee to update.</param>
        void UpdateEmployee(Employee employee);
        /// <summary>
        /// Deletes an employee by identifier.
        /// </summary>
        /// <param name="id">The identifier of the employee to delete.</param>
        void DeleteEmployee(Guid id);
    }
}
