namespace SevenCrepee.Application.DTOs
{
    public record CartItemExtraDto(
        int id,
        string ExtraName,
        decimal Price
    );
}