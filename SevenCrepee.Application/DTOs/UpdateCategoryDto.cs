namespace SevenCrepee.Application.DTOs
{
    public class UpdateCategoryDto
    {
        public string NameEn { get; set; } = string.Empty;
        public string? DescriptionEn { get; set; }
        public string NameAr { get; set; } = string.Empty;
        public string? DescriptionAr { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
