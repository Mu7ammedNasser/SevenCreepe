using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SevenCreppe.Infrastructure.Options;
using System.Net.Http.Json;
using System.Text.Json;
using static System.Net.WebRequestMethods;

namespace SevenCreppe.Infrastructure.Services;

public class KashierPaymentService : IKashierPaymentService
{
    private const string Currency = "EGP";

    private readonly KashierOptions _options;
    private readonly HttpClient _httpClient;
    private readonly ILogger<KashierPaymentService> _logger;
    private readonly UserManager<ApplicationUser> _userManager;

    public KashierPaymentService(
        IOptions<KashierOptions> options,
        HttpClient httpClient,
        ILogger<KashierPaymentService> logger,
        UserManager<ApplicationUser> userManager)
    {
        _options = options.Value;
        _httpClient = httpClient;
        _logger = logger;
        _userManager = userManager;
    }

    public async Task<PaymentResult> ChargeAsync(string userId, decimal amount, string orderId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        var userEmail = user?.Email ?? "customer@yourdomain.com";
        var name = user?.UserName ?? "CustomerName";
        var isTest = _options.IsTestMode;

        var apiKey = isTest ? _options.TestApiKey : _options.LiveApiKey;
        var secret = isTest ? _options.TestSecret : _options.LiveSecret;
        var baseUrl = isTest ? _options.TestBaseUrl : _options.LiveBaseUrl;

        // Using the exact payload structure from the Kashier documentation

        var merchantOrderId = $"{orderId}-{Guid.NewGuid()}";
        var requestPayload = new
        {
            merchantId = _options.MerchantCode,
            amount = amount.ToString("F2", System.Globalization.CultureInfo.InvariantCulture),
            currency = Currency,
            order = merchantOrderId,
            paymentType = "credit",

            //merchantRedirect = "https://example.com/redirect",
            //merchantRedirect = "http://localhost:8080/",
            //merchantRedirect = "https://www.youtube.com/",

            merchantRedirect = "https://7crepee.vercel.app/",
                                
            display = "en",
            type = "one-time",
            allowedMethods = "card,wallet",
            customer = new
            {
                name = name,
                email = userEmail,
                reference = userId,
            },
            //serverWebhook = "https://brethren-kilobyte-deflected.ngrok-free.dev/api/payments/webhook"

            serverWebhook = "https://7-creepe.runasp.net/api/payments/webhook"
        };

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, baseUrl)
        {
            Content = JsonContent.Create(requestPayload)
        };

        // Add the authentication headers
        httpRequest.Headers.Add("Authorization", secret);
        httpRequest.Headers.Add("api-key", apiKey);

        // Send the request
        var response = await _httpClient.SendAsync(httpRequest);

        if (!response.IsSuccessStatusCode)
        {
            var responseBody = await response.Content.ReadAsStringAsync();
            _logger.LogWarning(
                "Kashier payment failed. Status: {StatusCode}. Response: {ResponseBody}",
                response.StatusCode,
                responseBody);
            // TEMP: expose Kashier's real error to diagnose production issue. Revert to "Payment failed." after fixing.
            return new PaymentResult { IsSuccess = false, Message = $"Payment failed. Kashier {(int)response.StatusCode}: {responseBody}" };
        }

        // Read the success response to get the session details (like the payment URL)
        var successBody = await response.Content.ReadAsStringAsync();
        _logger.LogInformation("Kashier payment session created: {ResponseBody}", successBody);

        string paymentUrl = string.Empty;
        try
        {
            // Parse the JSON string
            using var jsonDoc = JsonDocument.Parse(successBody);

            // Kashier usually puts the link inside: { "response": { "source": { "url": "..." } } }
            // If it throws an error, you can check your console logs to see the actual JSON shape!
            paymentUrl = jsonDoc.RootElement
                .GetProperty("sessionUrl")
                .GetString() ?? string.Empty;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to parse payment URL from Kashier response. Response: {ResponseBody}", successBody);
            return new PaymentResult { IsSuccess = false, Message = "Failed to parse payment URL." };
        }
        // --- NEW CODE END ---

        return new PaymentResult
        {
            IsSuccess = true,
            Message = "Payment success.",
            PaymentUrl = paymentUrl // Assign the extracted URL here!
        };
    }
}