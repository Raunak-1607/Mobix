using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Mobix.DTOs;
using Mobix.Guard;
using Tier_X_App.BLL.Services;

namespace Mobix.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [RoleAuthorizer("Customer")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        private readonly IMapper _mapper;

        public CartController(ICartService cartService, IMapper mapper)
        {
            _cartService = cartService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetMyCart()
        {
            var customerId = HttpContext.Session.GetString("UserId")!;
            var cart = await _cartService.GetOrCreateActiveCart(customerId);
            return Ok(_mapper.Map<CartDto>(cart));
        }

        [HttpPost("items")]
        public async Task<IActionResult> AddItem([FromBody] AddCartItemDto dto)
        {
            try
            {
                var customerId = HttpContext.Session.GetString("UserId")!;
                var cart = await _cartService.AddItemToCart(customerId, dto.ProductId, dto.Quantity);
                return Ok(_mapper.Map<CartDto>(cart));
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

        [HttpPatch("items/{cartItemId}")]
        public async Task<IActionResult> UpdateItemQuantity(int cartItemId, [FromBody] UpdateCartItemDto dto)
        {
            try
            {
                var customerId = HttpContext.Session.GetString("UserId")!;
                await _cartService.UpdateCartItemQuantity(customerId, cartItemId, dto.Quantity);
                return Ok(new { message = "Cart item quantity updated successfully" });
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

        [HttpDelete("items/{cartItemId}")]
        public async Task<IActionResult> RemoveItem(int cartItemId)
        {
            try
            {
                var customerId = HttpContext.Session.GetString("UserId")!;
                await _cartService.RemoveCartItem(customerId, cartItemId);
                return Ok(new { message = "Item removed from cart" });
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

        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            var customerId = HttpContext.Session.GetString("UserId")!;
            await _cartService.ClearCart(customerId);
            return Ok(new { message = "Cart cleared successfully" });
        }
    }
}
