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
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _companyService;
        private readonly IMapper _mapper;

        public CompanyController(ICompanyService companyService, IMapper mapper)
        {
            _companyService = companyService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetCompanies()
        {
            var companies = await _companyService.GetCompanies();
            return Ok(_mapper.Map<List<CompanyDto>>(companies));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCompanyById(int id)
        {
            var company = await _companyService.GetCompanyById(id);
            if (company == null)
            {
                return NotFound(new { message = "Company not found" });
            }

            return Ok(_mapper.Map<CompanyDto>(company));
        }

        [HttpPost]
        public async Task<IActionResult> CreateCompany([FromBody] CreateCompanyDto dto)
        {
            var existingCompanies = await _companyService.GetCompanies();
            if (existingCompanies.Any())
            {
                var designation = HttpContext.Session.GetString("Designation");
                if (!string.Equals(designation, "Branch Manager", StringComparison.OrdinalIgnoreCase))
                {
                    return StatusCode(403, new { message = "Forbidden: Branch Manager access required" });
                }
            }

            var company = _mapper.Map<Company>(dto);
            await _companyService.CreateCompany(company);
            var result = _mapper.Map<CompanyDto>(company);
            return CreatedAtAction(nameof(GetCompanyById), new { id = result.Id }, result);
        }

        [HttpPatch("{id}")]
        [BranchManagerAuthorizer]
        public async Task<IActionResult> UpdateCompany(int id, [FromBody] CreateCompanyDto dto)
        {
            try
            {
                var company = _mapper.Map<Company>(dto);
                await _companyService.UpdateCompany(id, company);
                return Ok(new { message = "Company updated successfully" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [BranchManagerAuthorizer]
        public async Task<IActionResult> DeleteCompany(int id)
        {
            try
            {
                await _companyService.DeleteCompany(id);
                return Ok(new { message = "Company deleted successfully" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
