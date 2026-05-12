using Microsoft.Extensions.Options;
using SevenCreppe.Infrastructure.Options;
using System.Net.Http.Json;

namespace SevenCreppe.Infrastructure.Services;

public class KashierPaymentService : IKashierPaymentService
{
    private const string Currency = "EGP";

    private readonly KashierOptions _options;
    private readonly HttpClient _httpClient;

    public KashierPaymentService(IOptions<KashierOptions> options, HttpClient httpClient)
    {
        _options = options.Value;
        _httpClient = httpClient;
    }

    public async Task<PaymentResult> ChargeAsync(string userId, decimal amount)
    {
        var isTest = _options.IsTestMode;

        var apiKey = isTest ? _options.TestApiKey : _options.LiveApiKey;
        var secret = isTest ? _options.TestSecret : _options.LiveSecret;
        var baseUrl = isTest ? _options.TestBaseUrl : _options.LiveBaseUrl;

        var request = new
        {
            merchantId = _options.MerchantCode,
            amount,
            currency = Currency,
            apiKey,
            secret
        };

        var response = await _httpClient.PostAsJsonAsync($"{baseUrl}/charge", request);

        if (!response.IsSuccessStatusCode)
            return new PaymentResult { IsSuccess = false, Message = "Payment failed." };

        return new PaymentResult { IsSuccess = true, Message = "Payment success." };
    
    }
}