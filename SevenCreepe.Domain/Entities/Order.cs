namespace SevenCreepe.Domain
{
    public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public decimal Subtotal { get; set; }
        public decimal Tax { get; set; }
        public decimal ShippingFee { get; set; }
        public decimal TotalAmount { get; set; }
        public PaymentMethod PaymentMethod { get; set; } 
        public string PaymentStatus { get; set; } = string.Empty;
        public ICollection<OrderItem> OrderItems { get; set; } = new HashSet<OrderItem>();






    }
}
