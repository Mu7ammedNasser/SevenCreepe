namespace SevenCreppe.Infrastructure.Services
{
    public class PaymentResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? TransactionId { get; set; }
        public string? PaymentUrl { get; set; }
    }
    public interface IKashierPaymentService
    {
        Task<PaymentResult> ChargeAsync(string userId, decimal amount, string orderId);
    }
}