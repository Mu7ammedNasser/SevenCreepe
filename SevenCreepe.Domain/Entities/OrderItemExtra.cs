namespace SevenCreepe.Domain
{
    public class OrderItemExtra
    {
        public int Id { get; set; }
        public int OrderItemId { get; set; }
        public int ExtraId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public OrderItem OrderItem { get; set; } = null!;
        public Extra Extra { get; set; } = null!;
    }
}