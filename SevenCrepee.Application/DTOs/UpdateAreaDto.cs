namespace SevenCrepee.Application.DTOs
{
    public class UpdateAreaDto
    {
        public string NameAr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public decimal ShippingPrice { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
