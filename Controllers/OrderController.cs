using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Mobix.DTOs;
using Mobix.Guard;
using Tier_X_App.BLL.Services;

namespace Mobix.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [SessionAuthorizer]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IMapper _mapper;

        public OrderController(IOrderService orderService, IMapper mapper)
        {
            _orderService = orderService;
            _mapper = mapper;
        }

        [HttpPost("checkout")]
        [RoleAuthorizer("Customer")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutDto dto)
        {
            try
            {
                var customerId = HttpContext.Session.GetString("UserId")!;
                var order = await _orderService.CheckoutFromCart(customerId, dto.BranchId, dto.ShippingAddress);
                var result = _mapper.Map<OrderDto>(order);
                return CreatedAtAction(nameof(GetOrderById), new { id = result.Id }, result);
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

        [HttpGet("my-orders")]
        [RoleAuthorizer("Customer")]
        public async Task<IActionResult> GetMyOrders()
        {
            var customerId = HttpContext.Session.GetString("UserId")!;
            var orders = await _orderService.GetOrdersByCustomerId(customerId);
            return Ok(_mapper.Map<List<OrderDto>>(orders));
        }

        [HttpGet("branch-orders")]
        [RoleAuthorizer("Employee")]
        public async Task<IActionResult> GetBranchOrders()
        {
            var branchId = int.Parse(HttpContext.Session.GetString("BranchId")!);
            var orders = await _orderService.GetOrdersByBranchId(branchId);
            return Ok(_mapper.Map<List<OrderDto>>(orders));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var order = await _orderService.GetOrderById(id);
            if (order == null)
            {
                return NotFound(new { message = "Order not found" });
            }

            var role = HttpContext.Session.GetString("Role");
            if (role == "Customer")
            {
                var customerId = HttpContext.Session.GetString("UserId")!;
                if (order.CustomerId != customerId)
                {
                    return StatusCode(403, new { message = "Forbidden: you can only view your own orders" });
                }
            }
            else if (role == "Employee")
            {
                var branchId = int.Parse(HttpContext.Session.GetString("BranchId")!);
                if (order.BranchId != branchId)
                {
                    return StatusCode(403, new { message = "Forbidden: you can only view orders for your assigned branch" });
                }
            }

            return Ok(_mapper.Map<OrderDto>(order));
        }

        [HttpPatch("{id}/status")]
        [RoleAuthorizer("Employee")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusDto dto)
        {
            try
            {
                var branchId = int.Parse(HttpContext.Session.GetString("BranchId")!);
                await _orderService.UpdateOrderStatus(id, dto.Status, branchId);
                return Ok(new { message = $"Order status updated to '{dto.Status}'" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{id}/cancel")]
        [RoleAuthorizer("Customer")]
        public async Task<IActionResult> CancelOrder(int id)
        {
            try
            {
                var customerId = HttpContext.Session.GetString("UserId")!;
                await _orderService.CancelCustomerOrder(id, customerId);
                return Ok(new { message = "Order cancelled successfully" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
