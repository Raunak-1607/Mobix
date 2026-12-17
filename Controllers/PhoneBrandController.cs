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
    public class PhoneBrandController : ControllerBase
    {
        private readonly IPhoneBrandService _brandService;
        private readonly IMapper _mapper;

        public PhoneBrandController(IPhoneBrandService brandService, IMapper mapper)
        {
            _brandService = brandService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetPhoneBrands()
        {
            var brands = await _brandService.GetPhoneBrands();
            return Ok(_mapper.Map<List<PhoneBrandDto>>(brands));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPhoneBrandById(int id)
        {
            var brand = await _brandService.GetPhoneBrandById(id);
            if (brand == null)
            {
                return NotFound(new { message = "Phone brand not found" });
            }

            return Ok(_mapper.Map<PhoneBrandDto>(brand));
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchPhoneBrands([FromQuery] string keyword)
        {
            var brands = await _brandService.SearchPhoneBrands(keyword ?? string.Empty);
            return Ok(_mapper.Map<List<PhoneBrandDto>>(brands));
        }

        [HttpPost]
        [RoleAuthorizer("Employee")]
        public async Task<IActionResult> CreatePhoneBrand([FromBody] CreatePhoneBrandDto dto)
        {
            try
            {
                var brand = _mapper.Map<PhoneBrand>(dto);
                await _brandService.CreatePhoneBrand(brand);
                var result = _mapper.Map<PhoneBrandDto>(brand);
                return CreatedAtAction(nameof(GetPhoneBrandById), new { id = result.Id }, result);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{id}")]
        [RoleAuthorizer("Employee")]
        public async Task<IActionResult> UpdatePhoneBrand(int id, [FromBody] CreatePhoneBrandDto dto)
        {
            try
            {
                var brand = _mapper.Map<PhoneBrand>(dto);
                await _brandService.UpdatePhoneBrand(id, brand);
                return Ok(new { message = "Phone brand updated successfully" });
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

        [HttpDelete("{id}")]
        [RoleAuthorizer("Employee")]
        public async Task<IActionResult> DeletePhoneBrand(int id)
        {
            try
            {
                await _brandService.DeletePhoneBrand(id);
                return Ok(new { message = "Phone brand deleted successfully" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
