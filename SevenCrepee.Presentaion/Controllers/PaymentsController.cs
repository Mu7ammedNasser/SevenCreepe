using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SevenCreepe.Domain;
using SevenCreepe.Domain.Repositories;
using SevenCreppe.Infrastructure.Options;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SevenCrepee.Presentaion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly KashierOptions _kashierOptions;
        private readonly ILogger<PaymentsController> _logger;

        public PaymentsController(
            IUnitOfWork unitOfWork,
            IOptions<KashierOptions> kashierOptions,
            ILogger<PaymentsController> logger)
        {
            _unitOfWork = unitOfWork;
            _kashierOptions = kashierOptions.Value;
            _logger = logger;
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

            if (payload.Event == "pay" && payload.Data.Status == "SUCCESS")
            {
                if (int.TryParse(payload.Data.MerchantOrderId, out int orderId))
                {
                    var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
                    if (order != null)
                    {
                        order.PaymentStatus = PaymentStatus.Paid;
                        order.Status = OrderStatus.Preparing;
                        var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(order.UserId);


                        if (cart?.CartItems?.Count > 0)
                            _unitOfWork.CartItems.DeleteRange(cart.CartItems);
                        await _unitOfWork.SaveChangesAsync();

                        _logger.LogInformation("✅ Order {OrderId} marked as Paid. Cart cleared for user {UserId}.", orderId, order.UserId);
                    }
                    else
                    {
                        _logger.LogWarning("❌ Order {OrderId} not found in DB.", orderId);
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