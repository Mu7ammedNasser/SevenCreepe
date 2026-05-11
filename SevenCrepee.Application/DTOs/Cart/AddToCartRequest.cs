namespace SevenCrepee.Application.DTOs
{
    public record AddToCartRequest
        (
        int ProductId,
        int? VariantId,
        int Quantity,
        IEnumerable<int>? ExtraIds,
        string? Notes
    );

}
