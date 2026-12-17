using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Mobix.DTOs;
using Mobix.Guard;
using Tier_X_App.BLL.Services;

namespace Mobix.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockController : ControllerBase
    {
        private readonly IStockService _stockService;
        private readonly IMapper _mapper;

        public StockController(IStockService stockService, IMapper mapper)
        {
            _stockService = stockService;
            _mapper = mapper;
        }

        // Employee views stock for their assigned branch
        [HttpGet]
        [RoleAuthorizer("Employee")]
        public async Task<IActionResult> GetMyBranchStock()
        {
            var branchId = int.Parse(HttpContext.Session.GetString("BranchId")!);
            var stocks = await _stockService.GetStocksByBranchId(branchId);
            return Ok(_mapper.Map<List<StockDto>>(stocks));
        }

        // Employee / Branch Manager views low-stock products in their assigned branch
        [HttpGet("low-stock")]
        [RoleAuthorizer("Employee")]
        public async Task<IActionResult> GetLowStock([FromQuery] int threshold = 5)
        {
            var branchId = int.Parse(HttpContext.Session.GetString("BranchId")!);
            var stocks = await _stockService.GetLowStocksByBranchId(branchId, threshold);
            return Ok(_mapper.Map<List<StockDto>>(stocks));
        }

        // Customers and employees can view product availability across branches
        [HttpGet("product/{productId}")]
        public async Task<IActionResult> GetStockByProduct(int productId)
        {
            var stocks = await _stockService.GetStocksByProductId(productId);
            return Ok(_mapper.Map<List<StockDto>>(stocks));
        }

        // Employee adds or creates stock for their assigned branch
        [HttpPost]
        [RoleAuthorizer("Employee")]
        public async Task<IActionResult> AddStock([FromBody] AddStockDto dto)
        {
            try
            {
                var branchId = int.Parse(HttpContext.Session.GetString("BranchId")!);
                var stock = await _stockService.AddOrCreateStock(dto.ProductId, branchId, dto.Quantity);
                var updated = await _stockService.GetStockById(stock.Id);
                return Ok(_mapper.Map<StockDto>(updated));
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

        // Employee updates stock quantity for their assigned branch
        [HttpPatch("{id}")]
        [RoleAuthorizer("Employee")]
        public async Task<IActionResult> UpdateStockQuantity(int id, [FromBody] UpdateStockQuantityDto dto)
        {
            try
            {
                var branchId = int.Parse(HttpContext.Session.GetString("BranchId")!);
                await _stockService.UpdateStockQuantity(id, dto.Quantity, branchId);
                return Ok(new { message = "Stock quantity updated successfully" });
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
    }
}
