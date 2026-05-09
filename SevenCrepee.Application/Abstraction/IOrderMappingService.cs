using SevenCreepe.Domain;

namespace SevenCrepee.Application.Abstraction
{

    public interface IOrderMappingService
    {

        List<OrderItem> MapCartItemsToOrderItems(IEnumerable<CartItem> cartItems, int orderId, string userId);
        List<OrderItemExtra> MapCartItemExtrasToOrderItemExtras(IReadOnlyList<CartItem> cartItems, IReadOnlyList<OrderItem> orderItems);
    }
}
