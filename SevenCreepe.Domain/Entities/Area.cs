namespace SevenCreepe.Domain
{
    public class Area
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal ShippingPrice { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<Order> Orders { get; set; } = new HashSet<Order>();
    }
}
