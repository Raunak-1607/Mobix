using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Mobix.DTOs;
using Mobix.Guard;
using Tier_X_App.BLL.Services;
using Tier_X_App.DAL.Model;

namespace Mobix.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchController : ControllerBase
    {
        private readonly IBranchService _branchService;
        private readonly IMapper _mapper;

        public BranchController(IBranchService branchService, IMapper mapper)
        {
            _branchService = branchService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetBranches()
        {
            var branches = await _branchService.GetBranches();
            return Ok(_mapper.Map<List<BranchDto>>(branches));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBranchById(int id)
        {
            var branch = await _branchService.GetBranchById(id);
            if (branch == null)
            {
                return NotFound(new { message = "Branch not found" });
            }

            return Ok(_mapper.Map<BranchDto>(branch));
        }

        [HttpGet("company/{companyId}")]
        public async Task<IActionResult> GetBranchesByCompanyId(int companyId)
        {
            var branches = await _branchService.GetBranchesByCompanyId(companyId);
            return Ok(_mapper.Map<List<BranchDto>>(branches));
        }

        [HttpPost]
        public async Task<IActionResult> CreateBranch([FromBody] CreateBranchDto dto)
        {
            var existingBranches = await _branchService.GetBranches();
            if (existingBranches.Any())
            {
                var designation = HttpContext.Session.GetString("Designation");
                if (!string.Equals(designation, "Branch Manager", StringComparison.OrdinalIgnoreCase))
                {
                    return StatusCode(403, new { message = "Forbidden: Branch Manager access required" });
                }
            }

            try
            {
                var branch = _mapper.Map<Branch>(dto);
                await _branchService.CreateBranch(branch);
                var result = _mapper.Map<BranchDto>(branch);
                return CreatedAtAction(nameof(GetBranchById), new { id = result.Id }, result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPatch("{id}")]
        [BranchManagerAuthorizer]
        public async Task<IActionResult> UpdateBranch(int id, [FromBody] CreateBranchDto dto)
        {
            try
            {
                var branch = _mapper.Map<Branch>(dto);
                await _branchService.UpdateBranch(id, branch);
                return Ok(new { message = "Branch updated successfully" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [BranchManagerAuthorizer]
        public async Task<IActionResult> DeleteBranch(int id)
        {
            try
            {
                await _branchService.DeleteBranch(id);
                return Ok(new { message = "Branch deleted successfully" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
