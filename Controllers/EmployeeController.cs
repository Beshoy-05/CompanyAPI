using Company_Management_Web_API.IRepository;
using Company_Management_Web_API.models;
using Microsoft.AspNetCore.Mvc;

namespace Company_Management_Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeServices _employee;

        public EmployeeController(IEmployeeServices employee)
        {
            _employee = employee;
        }

        [HttpPost]
        public IActionResult AddEmployee(Employee employee)
        {
            try
            {
                if (employee == null)
                    return BadRequest("Employee data is required.");

                _employee.Add(employee);
                return Ok(new { message = "Employee added successfully!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            try
            {
                var employees = _employee.getAll();
                if (employees == null || !employees.Any())
                    return NotFound("No employees found.");

                return Ok(employees);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving data: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            try
            {
                var emp = _employee.getById(id);
                if (emp == null)
                    return NotFound($"Employee with ID {id} not found.");

                return Ok(emp);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving employee: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            try
            {
                var emp = _employee.getById(id);
                if (emp == null)
                    return NotFound($"Employee with ID {id} not found.");

                _employee.Delete(id);
                return Ok(new { message = "Employee deleted successfully!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error deleting employee: {ex.Message}");
            }
        }

        [HttpPut]
        public IActionResult UpdateEmployee(Employee emp)
        {
            try
            {
                if (emp == null)
                    return BadRequest("Employee data is required.");

                var existing = _employee.getById(emp.Id);
                if (existing == null)
                    return NotFound($"Employee with ID {emp.Id} not found.");

                _employee.Update(emp);
                return Ok(new { message = "Employee updated successfully!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating employee: {ex.Message}");
            }
        }
    }
}
