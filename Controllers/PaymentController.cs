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
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly IOrderService _orderService;
        private readonly IMapper _mapper;

        public PaymentController(
            IPaymentService paymentService,
            IOrderService orderService,
            IMapper mapper)
        {
            _paymentService = paymentService;
            _orderService = orderService;
            _mapper = mapper;
        }

        [HttpPost]
        [RoleAuthorizer("Customer")]
        public async Task<IActionResult> CreatePayment([FromBody] CreatePaymentDto dto)
        {
            try
            {
                var customerId = HttpContext.Session.GetString("UserId")!;
                var payment = await _paymentService.CreatePayment(dto.OrderId, customerId, dto.PaymentMethod, dto.TransactionId);
                return Ok(_mapper.Map<PaymentDto>(payment));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("my-payments")]
        [RoleAuthorizer("Customer")]
        public async Task<IActionResult> GetMyPayments()
        {
            var customerId = HttpContext.Session.GetString("UserId")!;
            var payments = await _paymentService.GetPaymentsByCustomerId(customerId);
            return Ok(_mapper.Map<List<PaymentDto>>(payments));
        }

        [HttpGet("branch-payments")]
        [RoleAuthorizer("Employee")]
        public async Task<IActionResult> GetBranchPayments()
        {
            var branchId = int.Parse(HttpContext.Session.GetString("BranchId")!);
            var payments = await _paymentService.GetPaymentsByBranchId(branchId);
            return Ok(_mapper.Map<List<PaymentDto>>(payments));
        }

        [HttpGet("order/{orderId}")]
        public async Task<IActionResult> GetPaymentsByOrderId(int orderId)
        {
            var order = await _orderService.GetOrderById(orderId);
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
                    return StatusCode(403, new { message = "Forbidden: you can only view payments for your own orders" });
                }
            }
            else if (role == "Employee")
            {
                var branchId = int.Parse(HttpContext.Session.GetString("BranchId")!);
                if (order.BranchId != branchId)
                {
                    return StatusCode(403, new { message = "Forbidden: you can only view payments for orders in your branch" });
                }
            }

            var payments = await _paymentService.GetPaymentsByOrderId(orderId);
            return Ok(_mapper.Map<List<PaymentDto>>(payments));
        }

        [HttpPatch("{id}/status")]
        [RoleAuthorizer("Employee")]
        public async Task<IActionResult> UpdatePaymentStatus(int id, [FromBody] UpdatePaymentStatusDto dto)
        {
            try
            {
                var branchId = int.Parse(HttpContext.Session.GetString("BranchId")!);
                await _paymentService.UpdatePaymentStatus(id, dto.Status, branchId);
                return Ok(new { message = $"Payment status updated to '{dto.Status}'" });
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
