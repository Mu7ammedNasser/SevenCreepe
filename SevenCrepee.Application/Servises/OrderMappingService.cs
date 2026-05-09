using Mapster;
using SevenCreepe.Domain;
using SevenCrepee.Application.Abstraction;

namespace SevenCrepee.Application.Servises
{

    public class OrderMappingService : IOrderMappingService
    {
        public List<OrderItem> MapCartItemsToOrderItems(
            IEnumerable<CartItem> cartItems,
            int orderId,
            string userId)
        {
            return cartItems.Select(cartItem =>
            {
                // [Fathi 9/5/2026 7:30 PM]

                // this step inclide mapping of ProductId, VariantId, Quantity, UnitPrice, Note
                var orderItem = cartItem.Adapt<OrderItem>(); 

                orderItem.OrderId = orderId;
                orderItem.UserId = userId; // Will Be Removed because  Naser add this without any usage in the code 😎😎😎😝😝😝😝😝

                return orderItem;
            }).ToList();
        }

        public List<OrderItemExtra> MapCartItemExtrasToOrderItemExtras(
            IReadOnlyList<CartItem> cartItems,
            IReadOnlyList<OrderItem> orderItems)
        {
            var extras = new List<OrderItemExtra>();

            for (var i = 0; i < cartItems.Count; i++)
            {
                var cartItem = cartItems[i];
                var orderItemId = orderItems[i].Id;

                if (cartItem.Extras is null || !cartItem.Extras.Any())
                    continue;

                foreach (var extra in cartItem.Extras)
                {
                    var orderItemExtra = extra.Adapt<OrderItemExtra>();

                    orderItemExtra.OrderItemId = orderItemId;

                    extras.Add(orderItemExtra);
                }
            }

            return extras;
        }
    }
}
