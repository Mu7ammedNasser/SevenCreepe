namespace SevenCrepee.Application.DTOs
{
    public class ProductVariantDto
    {
        public int Id { get; set; }
        public string NameEn { get; set; } = string.Empty;
        public string NameAr { get; set; } = string.Empty;
        public string? DescriptionEn { get; set; }
        public string? DescriptionAr { get; set; }
        public int Price { get; set; }
        public bool IsActive { get; set; }
        public int ProductId { get; set; }

    }
}

