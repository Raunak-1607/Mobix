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
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IMapper _mapper;

        public ProductController(IProductService productService, IMapper mapper)
        {
            _productService = productService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _productService.GetProducts();
            return Ok(_mapper.Map<List<ProductDto>>(products));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _productService.GetProductById(id);
            if (product == null)
            {
                return NotFound(new { message = "Product not found" });
            }

            return Ok(_mapper.Map<ProductDto>(product));
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchProducts(
            [FromQuery] string? keyword,
            [FromQuery] int? brandId,
            [FromQuery] int? categoryId)
        {
            var products = await _productService.SearchProducts(keyword, brandId, categoryId);
            return Ok(_mapper.Map<List<ProductDto>>(products));
        }

        [HttpPost]
        [RoleAuthorizer("Employee")]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto dto)
        {
            try
            {
                var product = _mapper.Map<Product>(dto);
                await _productService.CreateProduct(product);
                var created = await _productService.GetProductById(product.Id);
                var result = _mapper.Map<ProductDto>(created);
                return CreatedAtAction(nameof(GetProductById), new { id = result.Id }, result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{id}")]
        [RoleAuthorizer("Employee")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] CreateProductDto dto)
        {
            try
            {
                var product = _mapper.Map<Product>(dto);
                await _productService.UpdateProduct(id, product);
                return Ok(new { message = "Product updated successfully" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [RoleAuthorizer("Employee")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                await _productService.DeleteProduct(id);
                return Ok(new { message = "Product deleted successfully" });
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
