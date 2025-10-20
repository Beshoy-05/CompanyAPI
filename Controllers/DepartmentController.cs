using Company_Management_Web_API.IRepository;
using Company_Management_Web_API.models;
using Microsoft.AspNetCore.Mvc;

namespace Company_Management_Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentServices _department;

        public DepartmentController(IDepartmentServices department)
        {
            _department = department;
        }

        [HttpPost]
        public IActionResult AddDepartment(Department dept)
        {
            try
            {
                if (dept == null)
                    return BadRequest("Department data is required.");

                _department.Add(dept);
                return Ok(new { message = "Department added successfully!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult GetAllDepartments()
        {
            try
            {
                var depts = _department.getAll();
                if (depts == null || !depts.Any())
                    return NotFound("No departments found.");

                return Ok(depts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving departments: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetDepartmentById(int id)
        {
            try
            {
                var dept = _department.getById(id);
                if (dept == null)
                    return NotFound($"Department with ID {id} not found.");

                return Ok(dept);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving department: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteDepartment(int id)
        {
            try
            {
                var dept = _department.getById(id);
                if (dept == null)
                    return NotFound($"Department with ID {id} not found.");

                _department.Delete(id);
                return Ok(new { message = "Department deleted successfully!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error deleting department: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateDepartment(Department dept)
        {
            try
            {
                if (dept == null)
                    return BadRequest("Department data is required.");

                var existing = _department.getById(dept.Id);
                if (existing == null)
                    return NotFound($"Department with ID {dept.Id} not found.");

                _department.Update(dept);
                return Ok(new { message = "Department updated successfully!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating department: {ex.Message}");
            }
        }
    }
}
