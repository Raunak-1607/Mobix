using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Mobix.DTOs;
using Mobix.Guard;
using Tier_X_App.BLL.Services;

namespace Mobix.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly IMapper _mapper;

        public EmployeeController(IEmployeeService employeeService, IMapper mapper)
        {
            _employeeService = employeeService;
            _mapper = mapper;
        }

        // One-time bootstrap endpoint to create the very first Branch Manager when no employees exist yet
        [HttpPost("bootstrap-manager")]
        public async Task<IActionResult> BootstrapBranchManager([FromBody] BootstrapManagerDto dto)
        {
            var existingEmployees = await _employeeService.GetEmployees();
            if (existingEmployees.Any())
            {
                return StatusCode(403, new { message = "Bootstrap disabled: employees already exist. Use Branch Manager login." });
            }

            try
            {
                var employee = await _employeeService.CreateEmployee(
                    dto.Name, dto.Email, dto.Password, dto.Phone, dto.BranchId, "Branch Manager");

                var created = await _employeeService.GetEmployeeById(employee.Id);
                return Ok(new { message = "Initial Branch Manager created", employee = _mapper.Map<EmployeeDto>(created) });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("me")]
        [RoleAuthorizer("Employee")]
        public async Task<IActionResult> GetMyEmployeeProfile()
        {
            var userId = HttpContext.Session.GetString("UserId")!;
            var employee = await _employeeService.GetEmployeeByUserId(userId);
            if (employee == null)
            {
                return NotFound(new { message = "Employee record not found" });
            }

            return Ok(_mapper.Map<EmployeeDto>(employee));
        }

        [HttpGet]
        [BranchManagerAuthorizer]
        public async Task<IActionResult> GetMyBranchEmployees()
        {
            var branchId = int.Parse(HttpContext.Session.GetString("BranchId")!);
            var employees = await _employeeService.GetEmployeesByBranchId(branchId);
            return Ok(_mapper.Map<List<EmployeeDto>>(employees));
        }

        [HttpGet("{id}")]
        [BranchManagerAuthorizer]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var branchId = int.Parse(HttpContext.Session.GetString("BranchId")!);
            var employee = await _employeeService.GetEmployeeById(id);
            if (employee == null)
            {
                return NotFound(new { message = "Employee not found" });
            }

            if (employee.BranchId != branchId)
            {
                return StatusCode(403, new { message = "Forbidden: cannot access employees from another branch" });
            }

            return Ok(_mapper.Map<EmployeeDto>(employee));
        }

        [HttpPost]
        [BranchManagerAuthorizer]
        public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeDto dto)
        {
            try
            {
                var managerBranchId = int.Parse(HttpContext.Session.GetString("BranchId")!);
                var employee = await _employeeService.CreateEmployee(
                    dto.Name, dto.Email, dto.Password, dto.Phone, managerBranchId, dto.Designation);

                var created = await _employeeService.GetEmployeeById(employee.Id);
                var result = _mapper.Map<EmployeeDto>(created);
                return CreatedAtAction(nameof(GetEmployeeById), new { id = result.Id }, result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{id}/designation")]
        [BranchManagerAuthorizer]
        public async Task<IActionResult> UpdateDesignation(int id, [FromBody] UpdateDesignationDto dto)
        {
            try
            {
                var managerBranchId = int.Parse(HttpContext.Session.GetString("BranchId")!);
                await _employeeService.UpdateEmployeeDesignation(id, managerBranchId, dto.Designation);
                return Ok(new { message = "Employee designation updated successfully" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [BranchManagerAuthorizer]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            try
            {
                var managerBranchId = int.Parse(HttpContext.Session.GetString("BranchId")!);
                await _employeeService.DeleteEmployee(id, managerBranchId);
                return Ok(new { message = "Employee removed successfully" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
        }
    }
}
