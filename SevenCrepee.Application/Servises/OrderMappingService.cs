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
            return cartItems.Select(cartItem => new OrderItem
            {
                OrderId = orderId,
                UserId = userId,
                ProductId = cartItem.ProductId,
                VariantId = cartItem.VariantId,
                Quantity = cartItem.Quantity,
                UnitPrice = cartItem.UnitPrice,
                Note = cartItem.Note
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
                    extras.Add(new OrderItemExtra
                    {
                        OrderItemId = orderItemId,
                        ExtraId = extra.ExtraId,
                        Quantity = extra.Quantity,
                        UnitPrice = extra.UnitPrice
                    });
                }
            }

            return extras;
        }
    }
}
