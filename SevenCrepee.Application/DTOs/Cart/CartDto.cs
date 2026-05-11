namespace SevenCrepee.Application.DTOs
{
    public record CartDto(

        int Id,
        string UserId,
        string Status,
        string? CouponCode,
        IEnumerable<CartItemDto> CartItems,
        decimal Subtotal,
        decimal ShippingCost,
        decimal TotalAmount

        );

}
