using SevenCreepe.Domain;

namespace SevenCrepee.Application.DTOs
{
    public class PlaceOrderDto
    {
        public string UserId { get; set; } = string.Empty;
        public PaymentMethod PaymentMethod { get; set; }
        public int AreaId { get; set; }
        public string ShippingAddress { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
    }
}
