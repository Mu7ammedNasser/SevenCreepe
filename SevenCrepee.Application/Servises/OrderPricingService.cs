using SevenCreepe.Domain;
using SevenCrepee.Application.Abstraction;

namespace SevenCrepee.Application.Servises
{

    public class OrderPricingService : IOrderPricingService
    {


        public (decimal subtotal, decimal totalAmount)
            CalculateOrderTotals(IEnumerable<CartItem> cartItems, decimal areaShippingPrice)
        {
            var subtotal = cartItems.Sum( item => (item.UnitPrice * item.Quantity) + (item.Extras?.Sum(e => e.UnitPrice * e.Quantity) ?? 0)  );

            var totalAmount = subtotal + areaShippingPrice;

            return (subtotal, totalAmount);
        }
    }
}
