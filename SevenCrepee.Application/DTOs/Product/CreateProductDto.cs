namespace SevenCrepee.Application.DTOs
{
    public class CreateProductDto
    {
        public string NameEn { get; set; } = string.Empty;
        public string NameAr { get; set; } = string.Empty;

        public string? DescriptionEn { get; set; }
        public string? DescriptionAr { get; set; }

        public int BasePrice { get; set; }

        public bool IsActive { get; set; }
        public bool HasVariants { get; set; }

        public int CategoryId { get; set; }
        public string? ImageUrl { get; set; }

    }

    
}
