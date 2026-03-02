using API.Interfaces;
using API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeRepository _repo;

        public EmployeesController(IEmployeeRepository repo)
        {
            _repo = repo;
        }
         

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var response = await _repo.GetAllAsync();

                return Ok(ApiResponse<object?>.Success(response));  

            }
            catch(Exception ex)
            {
                return StatusCode(500,
                    ApiResponse<object>.Error("Something went wrong while Fetching Employee")
                );
            }
            
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await _repo.GetByIdAsync(id);
            if (employee == null)
                return NotFound(ApiResponse<Employee>.Error($"Employee with ID {id} not found"));

            return Ok(ApiResponse<Employee>.Success(employee));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Employee employee)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return BadRequest(ApiResponse<object?>.Error("Validation failed", errors));
                }

                if (await _repo.EmailExistsAsync(employee.Email))
                    return Conflict(ApiResponse<object>.Error("An employee with this email already exists"));

                if (await _repo.EmployeeCodeExistsAsync(employee.EmployeeCode))
                    return Conflict(ApiResponse<object>.Error("An employee with this employeecode already exists"));


                var created = await _repo.CreateAsync(employee);
                return CreatedAtAction(nameof(GetById), new { id = created.Id },
                    ApiResponse<object>.Success(created, "Employee created successfully"));

            }
            catch(Exception ex)
            {
                return StatusCode(500,
                    ApiResponse<object>.Error("Something went wrong while creating employee")
                );
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Employee employee)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return BadRequest(ApiResponse<object>.Error("Validation failed", errors));
            }

            if (await _repo.EmailExistsAsync(employee.Email, id))
                return Conflict(ApiResponse<object>.Error("An employee with this email already exists"));

            if (await _repo.EmployeeCodeExistsAsync(employee.EmployeeCode, id))
                return Conflict(ApiResponse<object>.Error("An employee with this employeeCode already exists"));

            var updated = await _repo.UpdateAsync(id, employee);
            if (updated == null)
                return NotFound(ApiResponse<object>.Error($"Employee with ID {id} not found"));

            return Ok(ApiResponse<object>.Success(updated, "Employee updated successfully"));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            if (!deleted)
                return NotFound(ApiResponse<bool>.Error($"Employee with ID {id} not found"));

            return Ok(ApiResponse<bool>.Success(true, "Employee deleted successfully"));
        }
    }
        
}
