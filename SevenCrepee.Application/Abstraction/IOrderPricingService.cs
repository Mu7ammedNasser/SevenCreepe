using System.Collections.Generic;
using SevenCreepe.Domain;

namespace SevenCrepee.Application.Abstraction
{

    public interface IOrderPricingService
    {
        (decimal subtotal, decimal totalAmount)
            CalculateOrderTotals(IEnumerable<CartItem> cartItems, decimal areaShippingPrice);
    }
}
