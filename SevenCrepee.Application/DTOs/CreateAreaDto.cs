namespace SevenCrepee.Application.DTOs
{
    public class CreateAreaDto
    {
        public string NameAr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public decimal ShippingPrice { get; set; }
    }
}
