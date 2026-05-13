using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SevenCreepe.Domain;
using SevenCreepe.Domain.Repositories;
using SevenCreppe.Infrastructure.Options;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json; // Needed for JSON parsing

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

            var secret = _kashierOptions.IsTestMode ? _kashierOptions.TestSecret : _kashierOptions.LiveSecret;

            // Compute what WE think the signature should be
            byte[] keyBytes = Encoding.UTF8.GetBytes(secret);
            byte[] payloadBytes = Encoding.UTF8.GetBytes(requestBody);
            using var hmac = new HMACSHA256(keyBytes);
            byte[] hashBytes = hmac.ComputeHash(payloadBytes);
            string computedSignature = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();

            _logger.LogWarning("=== WEBHOOK DEBUG ===");
            _logger.LogWarning("Incoming signature : {Sig}", signatureHeader);
            _logger.LogWarning("Computed signature : {Computed}", computedSignature);
            _logger.LogWarning("Secret used        : {Secret}", secret);
            _logger.LogWarning("Raw body           : {Body}", requestBody);

            // SKIP verification for now — just process it
            var payload = JsonSerializer.Deserialize<KashierWebhookPayload>(requestBody,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (payload?.data == null)
            {
                _logger.LogWarning("Payload is null or data is missing.");
                return Ok(); // Return 200 so Kashier stops retrying while we debug
            }

            _logger.LogWarning("Event: {Event} | Status: {Status} | OrderId: {OrderId}",
                payload.@event, payload.data.status, payload.data.merchantOrderId);

            if (payload.@event == "pay" && payload.data.status == "SUCCESS")
            {
                if (int.TryParse(payload.data.merchantOrderId, out int orderId))
                {
                    var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
                    if (order != null)
                    {
                        order.PaymentStatus = PaymentStatus.Paid;
                        order.Status = OrderStatus.Preparing;
                        await _unitOfWork.SaveChangesAsync();
                        _logger.LogInformation("✅ Order {OrderId} marked as Paid.", orderId);
                    }
                    else
                    {
                        _logger.LogWarning("❌ Order {OrderId} not found in DB.", orderId);
                    }
                }
            }

            return Ok();
        }

        //[HttpPost("webhook")]
        //public async Task<IActionResult> Webhook([FromBody] JsonElement rawPayload)
        //{
        //    // 1. Get the signature from the headers
        //    var signatureHeader = Request.Headers["x-kashier-signature"].FirstOrDefault();

        //    if (string.IsNullOrEmpty(signatureHeader))
        //    {
        //        _logger.LogWarning("Webhook received without a signature.");
        //        return BadRequest("Missing Signature");
        //    }

        //    // 2. Get the Secret Key (Test or Live)
        //    var secret = _kashierOptions.IsTestMode ? _kashierOptions.TestSecret : _kashierOptions.LiveSecret;

        //    // 3. Convert the incoming payload back to a raw string for accurate hashing
        //    string requestBody = rawPayload.GetRawText();

        //    // 4. Verify the Signature
        //    if (!VerifySignature(requestBody, signatureHeader, secret))
        //    {
        //        _logger.LogWarning("Webhook signature verification failed.");
        //        return BadRequest("Invalid Signature");
        //    }

        //    // 5. Deserialize the payload now that we know it is safe
        //    var payload = JsonSerializer.Deserialize<KashierWebhookPayload>(requestBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        //    if (payload == null || payload.data == null)
        //    {
        //        return BadRequest("Invalid Payload");
        //    }

        //    // 6. Update Order Status
        //    if (payload.@event == "pay" && payload.data.status == "SUCCESS")
        //    {
        //        if (int.TryParse(payload.data.merchantOrderId, out int orderId))
        //        {
        //            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
        //            if (order != null)
        //            {
        //                order.PaymentStatus = PaymentStatus.Paid;
        //                order.Status = OrderStatus.Preparing;

        //                await _unitOfWork.SaveChangesAsync();
        //                _logger.LogInformation("Order {OrderId} marked as Paid.", orderId);
        //            }
        //        }
        //    }

        //    // Kashier requires a 200 OK response to acknowledge receipt
        //    return Ok();
        //}

        private bool VerifySignature(string requestBody, string incomingSignature, string secret)
        {
            try
            {
                // Convert secret to bytes
                byte[] keyBytes = Encoding.UTF8.GetBytes(secret);
                // Convert raw JSON body to bytes
                byte[] payloadBytes = Encoding.UTF8.GetBytes(requestBody);

                // Compute HMAC-SHA256 Hash
                using (var hmac = new HMACSHA256(keyBytes))
                {
                    byte[] hashBytes = hmac.ComputeHash(payloadBytes);

                    // Convert hash to lowercase hex string
                    string computedSignature = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();

                    // Compare the signatures
                    return string.Equals(incomingSignature, computedSignature, StringComparison.OrdinalIgnoreCase);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying webhook signature.");
                return false;
            }
        }
    }

    // DTOs to map Kashier's incoming Webhook JSON
    public class KashierWebhookPayload
    {
        public string @event { get; set; }
        public KashierWebhookData data { get; set; }
    }

    public class KashierWebhookData
    {
        public string merchantOrderId { get; set; }
        public string status { get; set; }
        public decimal amount { get; set; }
        public string transactionId { get; set; }
    }
}