using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SevenCrepee.Application.Abstraction;
using SevenCrepee.Application.DTOs;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SevenCrepee.Presentaion.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost("place-order")]
        [Authorize]
        public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderDto placeOrderDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            var result = await _orderService.PlaceOrderAsync(userId, placeOrderDto);

            if (!result.IsSuccess) return BadRequest(result);
            return Ok(result);
        }
    }
}
