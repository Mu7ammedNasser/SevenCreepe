namespace SevenCreepe.Domain
{
    public class OrderItem
    {
        public int Id { get; set; }

        public string UserId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int? VariantId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string? Note { get; set; } = string.Empty;

        public Order Order { get; set; } = null!;
        public Product Product { get; set; } = null!;
        public ProductVariant? Variant { get; set; }
        public ICollection<OrderItemExtra> Extras { get; set; } = new HashSet<OrderItemExtra>();


    }
}