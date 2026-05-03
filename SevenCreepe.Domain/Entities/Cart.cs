namespace SevenCreepe.Domain
{
    public class Cart
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        // no navigation property to User, as we don't want to load the entire user when we load the cart
        // and this will follow clean architecture principles by keeping the domain not dependent on the infrastructure layer

        public string Status { get; set; } = string.Empty;
        public string? CouponCode { get; set; }

        public List<CartItem> CartItems { get; set; } = new List<CartItem>();



    }
}
