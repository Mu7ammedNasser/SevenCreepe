using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SevenCreppe.Infrastructure.Options;
using System.Net.Http.Json;

namespace SevenCreppe.Infrastructure.Services;

public class KashierPaymentService : IKashierPaymentService
{
    private const string Currency = "EGP";

    private readonly KashierOptions _options;
    private readonly HttpClient _httpClient;
    private readonly ILogger<KashierPaymentService> _logger;

    public KashierPaymentService(
        IOptions<KashierOptions> options,
        HttpClient httpClient,
        ILogger<KashierPaymentService> logger)
    {
        _options = options.Value;
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<PaymentResult> ChargeAsync(string userId, decimal amount)
    {
        var isTest = _options.IsTestMode;

        var apiKey = isTest ? _options.TestApiKey : _options.LiveApiKey;
        var secret = isTest ? _options.TestSecret : _options.LiveSecret;
        var baseUrl = isTest ? _options.TestBaseUrl : _options.LiveBaseUrl;

        // Using the exact payload structure from the Kashier documentation
        var requestPayload = new
        {
            merchantId = _options.MerchantCode,
            amount = amount.ToString("F2"),
            currency = Currency,
            order = Guid.NewGuid().ToString(), 
            paymentType = "credit",
            merchantRedirect = "https://example.com/redirect",
            display = "en",
            type = "one-time",
            allowedMethods = "card,wallet",
            customer = new
            {
                email = "test@example.com", 
                reference = userId
            },
            serverWebhook = "https://example.com/webhook"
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
            return new PaymentResult { IsSuccess = false, Message = "Payment failed." };
        }

        // Read the success response to get the session details (like the payment URL)
        var successBody = await response.Content.ReadAsStringAsync();
        _logger.LogInformation("Kashier payment session created: {ResponseBody}", successBody);

        return new PaymentResult { IsSuccess = true, Message = "Payment success." };
    }
}