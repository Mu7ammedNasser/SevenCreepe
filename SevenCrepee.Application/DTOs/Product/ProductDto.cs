using SevenCrepee.Application.DTOs;

namespace SevenCrepee.Application.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Slug { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public string NameAr { get; set; } = string.Empty;
        public string? DescriptionEn { get; set; }
        public string? DescriptionAr { get; set; }
        public int BasePrice { get; set; }
        public bool IsActive { get; set; }
        public bool HasVariants { get; set; }
        public string? ImageUrl { get; set; }
        public CategoryDto CategoryDto { get; set; } = null!;
        public ICollection<ProductVariantDto> VariantDtos { get; set; } = new HashSet<ProductVariantDto>();



    }
}
