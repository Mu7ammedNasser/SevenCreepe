namespace SevenCreepe.Domain
{
    public class CartItemExtra
    {
        public int Id { get; set; }
        public int CartItemId { get; set; }
        public int ExtraId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public CartItem CartItem { get; set; } = null!;
        public Extra Extra { get; set; } = null!;
    }
}