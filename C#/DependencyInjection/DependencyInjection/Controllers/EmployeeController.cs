﻿using DependencyInjection.DTOs;
using DependencyInjection.Services;
using DependencyInjection.Models;
using Microsoft.AspNetCore.Mvc;

namespace DependencyInjection.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly ILogger<EmployeeController> _logger;
        private readonly IEmployeeService _employeeService;
        public EmployeeController(ILogger<EmployeeController> logger, IEmployeeService employeeService)
        {
            _logger = logger;
            _employeeService = employeeService;
        }

        [HttpPost]
        public IActionResult AddEmployee([FromBody] CreateEmployeeDTO employee)
        {
            if(employee == null || string.IsNullOrWhiteSpace(employee.Name))
            {
                return BadRequest("Missing required employee data");
            }

            var addedEmployee = _employeeService.AddEmployee(employee);
            var createdEmployee = new GetEmployeeDTO
            {
                Id = addedEmployee.Id,
                Name = addedEmployee.Name,
                ManagerId = addedEmployee.ManagerId,
                EmployeeType = employee.EmployeeType,
                Email = addedEmployee.Email,
                PhoneNumber = addedEmployee.PhoneNumber,
                DateOfJoining = addedEmployee.DateOfJoining,
                Department = addedEmployee.Department,
                Designation = addedEmployee.Designation

            };
            return CreatedAtAction(nameof(GetEmployeeById), new { id = createdEmployee.Id }, createdEmployee);
        }

        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(Guid id)
        {
            var employee = _employeeService.GetEmployeeById(id);
            if (employee == null)
            {
                return NotFound("Employee does not exist.");
            }

            var employeeDto = new EmployeeDetailsDTO
            {
                Id = employee.Id,
                Name = employee.Name,
                ManagerId = employee.ManagerId,
                EmployeeType = GetEmployeeType(employee),
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                DateOfJoining = employee.DateOfJoining,
                Department = employee.Department,
                Designation = employee.Designation
            };

            return Ok(employeeDto);
        }


        [HttpGet]
        public IActionResult GetEmployees([FromQuery] EmployeeQueryParameters parameters)
        {
            _logger.LogInformation("Fetching all employees");
            var employees = _employeeService.GetAllEmployees(parameters);

            var employeeDtos = employees.Select(employee => new EmployeeDetailsDTO
            {
                Id = employee.Id,
                Name = employee.Name,
                ManagerId = employee.ManagerId,
                EmployeeType = GetEmployeeType(employee),
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                DateOfJoining = employee.DateOfJoining,
                Department = employee.Department,
                Designation = employee.Designation
            });
            return Ok(employeeDtos);
        }

        private static string GetEmployeeType(Employee employee) => employee.GetType().Name.Replace("Employee", "");
    }
}
