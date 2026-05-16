namespace SevenCreepe.Domain
{
    public class Product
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

        // relations
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public ICollection<ProductVariant> Variants { get; set; } = new HashSet<ProductVariant>();

    }
}