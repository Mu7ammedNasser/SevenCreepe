namespace SevenCreepe.Domain
{
    public class CartItem
    {
        public int Id { get; set; }
        public int CartId { get; set; }
        public int ProductId { get; set; }
        public int? VariantId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public string? Note { get; set; } = string.Empty;
        public Cart Cart { get; set; } = null!;

        public ProductVariant? Variant { get; set; } = null!;

        public Product Product { get; set; } = null!;
        public ICollection<CartItemExtra> Extras { get; set; } = new HashSet<CartItemExtra> { };




    }
}