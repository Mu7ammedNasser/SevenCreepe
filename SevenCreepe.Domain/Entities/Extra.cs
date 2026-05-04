namespace SevenCreepe.Domain
{
    public class Extra
    {
        public int Id { get; set; }
        public string NameEn { get; set; } = string.Empty;
        public string NameAr { get; set; } = string.Empty;
        public string? DescriptionEn { get; set; }
        public string? DescriptionAr { get; set; }
        public int Price { get; set; }
        public bool IsActive { get; set; }

        public ICollection<CartItemExtra> CartItemExtras { get; set; } = new HashSet<CartItemExtra>();
        public ICollection<OrderItemExtra> OrderItemExtras { get; set; } = new HashSet<OrderItemExtra>();
    }
}
