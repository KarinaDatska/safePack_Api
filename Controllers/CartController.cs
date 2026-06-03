using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using pakyvalniMaterialuApi.DTOs;
using pakyvalniMaterialuApi.Services;

namespace pakyvalniMaterialuApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet]
        public async Task<ActionResult<CartDto>> GetCart([FromQuery] string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return BadRequest("UserId є обов'язковим.");
            }

            if (!CanAccessUserCart(userId))
            {
                return Forbid();
            }

            return Ok(await _cartService.GetCartAsync(userId));
        }

        [HttpPost]
        public async Task<ActionResult<CartDto>> AddToCart([FromBody] AddToCartDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!CanAccessUserCart(dto.UserId))
            {
                return Forbid();
            }

            return Ok(await _cartService.AddToCartAsync(dto));
        }

        [HttpPut("update-quantity")]
        public async Task<ActionResult<CartDto>> UpdateQuantity(
            [FromQuery] string userId,
            [FromQuery] int productId,
            [FromQuery] int quantity)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return BadRequest("UserId є обов'язковим.");
            }

            if (!CanAccessUserCart(userId))
            {
                return Forbid();
            }

            if (productId <= 0)
            {
                return BadRequest("ProductId має бути більшим за 0.");
            }

            return Ok(await _cartService.UpdateQuantityAsync(userId, productId, quantity));
        }

        [HttpDelete("remove")]
        public async Task<ActionResult<CartDto>> RemoveFromCart(
            [FromQuery] string userId,
            [FromQuery] int productId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return BadRequest("UserId є обов'язковим.");
            }

            if (!CanAccessUserCart(userId))
            {
                return Forbid();
            }

            if (productId <= 0)
            {
                return BadRequest("ProductId має бути більшим за 0.");
            }

            return Ok(await _cartService.RemoveFromCartAsync(userId, productId));
        }

        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart([FromQuery] string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return BadRequest("UserId є обов'язковим.");
            }

            if (!CanAccessUserCart(userId))
            {
                return Forbid();
            }

            await _cartService.ClearCartAsync(userId);
            return NoContent();
        }

        private bool CanAccessUserCart(string userId)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);

            return currentUserId == userId || role == "Admin";
        }
    }
}
