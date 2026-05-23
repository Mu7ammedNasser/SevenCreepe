using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SevenCrepee.Application.Abstraction;
using SevenCrepee.Application.Constants;
using SevenCrepee.Application.DTOs;
using SevenCrepee.Presentaion.Hubs;
using System.Security.Claims;

namespace SevenCrepee.Presentaion.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IHubContext<OrderHub> _hubContext;

        public OrderController(IOrderService orderService, IHubContext<OrderHub> hubContext)
        {
            _orderService = orderService;
            _hubContext = hubContext;
        }

        [HttpPost("place-order")]
        [Authorize(Roles = RoleConstants.Customer)]
        public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderDto placeOrderDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var result = await _orderService.PlaceOrderAsync(userId, placeOrderDto);
            if (!result.IsSuccess) return BadRequest(result);

            // For cash orders, the service returns the order ID as the data.
            // Broadcast to admin immediately so it appears live without waiting for a webhook.
            if (placeOrderDto.PaymentMethod == SevenCreepe.Domain.PaymentMethod.cash
                && int.TryParse(result.Data, out int cashOrderId))
            {
                var orderDetails = await _orderService.GetOrderDetailsAsync(cashOrderId);
                if (orderDetails.IsSuccess && orderDetails.Data != null)
                {
                    await _hubContext.Clients.All.SendAsync("ReceiveNewOrder", new
                    {
                        id = orderDetails.Data.Id,
                        userId = orderDetails.Data.UserId,
                        status = orderDetails.Data.Status,
                        subtotal = orderDetails.Data.Subtotal,
                        shippingPrice = orderDetails.Data.ShippingPrice,
                        totalAmount = orderDetails.Data.TotalAmount,
                        paymentMethod = orderDetails.Data.PaymentMethod,
                        paymentStatus = orderDetails.Data.PaymentStatus,
                        shippingAddress = orderDetails.Data.ShippingAddress,
                        customerName = orderDetails.Data.CustomerName,
                        phoneNumber = orderDetails.Data.PhoneNumber,
                        areaId = orderDetails.Data.AreaId,
                        createdAt = orderDetails.Data.CreatedAt,
                        items = orderDetails.Data.Items
                    });
                }
            }

            return Ok(result);
        }

        [HttpGet("admin/orders")]
        [Authorize(Roles = RoleConstants.Admin)]
        public async Task<IActionResult> GetAllOrders([FromQuery] SevenCreepe.Domain.OrderStatus? status)
        {
            var result = await _orderService.GetAllOrdersAsync(status);
            if (!result.IsSuccess) return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("admin/orders/{orderId}")]
        [Authorize(Roles = RoleConstants.Admin)]
        public async Task<IActionResult> GetOrderDetails(int orderId)
        {
            var result = await _orderService.GetOrderDetailsAsync(orderId);
            if (!result.IsSuccess) return BadRequest(result);
            return Ok(result);
        }

        [HttpPut("admin/orders/{orderId}/status")]
        [Authorize(Roles = RoleConstants.Admin)]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, [FromBody] UpdateOrderStatusDto request)
        {
            var result = await _orderService.UpdateOrderStatusAsync(orderId, request.Status);
            if (!result.IsSuccess) return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("user/orders")]
        [Authorize(Roles = RoleConstants.Customer)]
        public async Task<IActionResult> GetUserOrders([FromQuery] SevenCreepe.Domain.OrderStatus? status)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();
            var result = await _orderService.GetUserOrdersAsync(userId, status);
            if (!result.IsSuccess) return BadRequest(result);
            return Ok(result);
        }
    }
}
