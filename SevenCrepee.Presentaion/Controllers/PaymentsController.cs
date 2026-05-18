using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SevenCreepe.Domain;
using SevenCreepe.Domain.Repositories;
using SevenCreppe.Infrastructure.Options;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.SignalR;
using SevenCrepee.Presentaion.Hubs;
using System.Text.Json;
using SevenCrepee.Application.DTOs;

namespace SevenCrepee.Presentaion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly KashierOptions _kashierOptions;
        private readonly ILogger<PaymentsController> _logger;
        private readonly IHubContext<OrderHub> _orderHubContext;

        public PaymentsController(
            IUnitOfWork unitOfWork,
            IOptions<KashierOptions> kashierOptions,
            ILogger<PaymentsController> logger,
            IHubContext<OrderHub> orderHubContext)
        {
            _unitOfWork = unitOfWork;
            _kashierOptions = kashierOptions.Value;
            _logger = logger;
            _orderHubContext = orderHubContext;
        }

        [HttpPost("webhook")]
        public async Task<IActionResult> Webhook()
        {
            Request.EnableBuffering();
            using var reader = new StreamReader(Request.Body, Encoding.UTF8, leaveOpen: true);
            string requestBody = await reader.ReadToEndAsync();
            Request.Body.Position = 0;

            var signatureHeader = Request.Headers["x-kashier-signature"].FirstOrDefault();
            if (string.IsNullOrWhiteSpace(signatureHeader))
                return BadRequest("Missing Signature");

            using var jsonDoc = JsonDocument.Parse(requestBody);
            var data = jsonDoc.RootElement.GetProperty("data");

            var signatureKeys = data.GetProperty("signatureKeys")
                .EnumerateArray()
                .Select(x => x.GetString()!)
                .OrderBy(x => x, StringComparer.Ordinal)
                .ToList();

            var signaturePayload = string.Join("&", signatureKeys.Select(key =>
            {
                var val = data.TryGetProperty(key, out var el)
                    ? (el.ValueKind == JsonValueKind.String ? el.GetString()! : el.GetRawText())
                    : string.Empty;
                return $"{key}={Uri.EscapeDataString(val)}";
            }));

            var apiKey = _kashierOptions.IsTestMode ? _kashierOptions.TestApiKey : _kashierOptions.LiveApiKey;
            var computedSignature = ComputeHmacSHA256(signaturePayload, apiKey);

            if (!string.Equals(signatureHeader, computedSignature, StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning("Webhook signature verification failed.");
                return BadRequest("Invalid Signature");
            }

            var payload = JsonSerializer.Deserialize<KashierWebhookPayload>(requestBody,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (payload?.Data == null)
                return BadRequest("Invalid Payload");

            if (payload.Event == "pay")
            {
                if (int.TryParse(payload.Data.MerchantOrderId.Split('-')[0], out int orderId))
                {
                    var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
                    if (order == null)
                    {
                        _logger.LogWarning("❌ Order {OrderId} not found in DB.", orderId);
                        return Ok();
                    }

                    if (payload.Data.Status == "SUCCESS")
                    {
                        order.PaymentStatus = PaymentStatus.Paid;
                        order.Status = OrderStatus.Pending;

                        // Clear the cart on successful online payment
                        var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(order.UserId);
                        if (cart?.CartItems?.Count > 0)
                            _unitOfWork.CartItems.DeleteRange(cart.CartItems);

                        await _unitOfWork.SaveChangesAsync();
                        _logger.LogInformation("✅ Order {OrderId} marked as Paid.", orderId);

                        var orderDto = new OrderResponseDto
                        {
                            Id = order.Id,
                            UserId = order.UserId,
                            Status = order.Status.ToString(),
                            Subtotal = order.Subtotal,
                            ShippingPrice = order.ShippingPrice,
                            TotalAmount = order.TotalAmount,
                            PaymentMethod = order.PaymentMethod.ToString(),
                            PaymentStatus = order.PaymentStatus.ToString(),
                            ShippingAddress = order.ShippingAddress,
                            CustomerName = order.CustomerName,
                            PhoneNumber = order.PhoneNumber,
                            AreaId = order.AreaId,
                            CreatedAt = order.CreatedAt
                        };

                        // Notify admin: new confirmed online order
                        await _orderHubContext.Clients.All.SendAsync("ReceiveNewOrder", orderDto);
                        // Also fire a dedicated event so the UI can show a "Payment Received" toast
                        await _orderHubContext.Clients.All.SendAsync("PaymentPaid", new { orderId, customerName = order.CustomerName });
                    }
                    else
                    {
                        // Payment failed — mark it so admin can see
                        order.PaymentStatus = PaymentStatus.Failed;
                        await _unitOfWork.SaveChangesAsync();
                        _logger.LogWarning("❌ Payment failed for Order {OrderId}. Status: {Status}", orderId, payload.Data.Status);

                        await _orderHubContext.Clients.All.SendAsync("PaymentFailed", new
                        {
                            orderId,
                            customerName = order.CustomerName,
                            status = payload.Data.Status
                        });
                    }
                }
            }

            return Ok();
        }

        private static string ComputeHmacSHA256(string message, string key)
        {
            var keyBytes = Encoding.UTF8.GetBytes(key);
            var messageBytes = Encoding.UTF8.GetBytes(message);
            using var hmac = new HMACSHA256(keyBytes);
            return BitConverter.ToString(hmac.ComputeHash(messageBytes))
                .Replace("-", "").ToLowerInvariant();
        }
    }

    public class KashierWebhookPayload
    {
        public string Event { get; set; } = string.Empty;
        public KashierWebhookData Data { get; set; } = new();
    }

    public class KashierWebhookData
    {
        public string MerchantOrderId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string TransactionId { get; set; } = string.Empty;
        public string TransactionResponseCode { get; set; } = string.Empty;
        public string Channel { get; set; } = string.Empty;
        public string Currency { get; set; } = string.Empty;
        public string Method { get; set; } = string.Empty;
        public string OrderReference { get; set; } = string.Empty;
        public string KashierOrderId { get; set; } = string.Empty;
    }
}