using System.Collections.Generic;

namespace SevenCrepee.Application.DTOs
{
    public class OrderDetailsDto : OrderResponseDto
    {
        public string AreaNameEn { get; set; } = string.Empty;
        public string AreaNameAr { get; set; } = string.Empty;
        public ICollection<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
    }

    public class OrderItemDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int? VariantId { get; set; }
        public string? VariantName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string? Note { get; set; }
        public ICollection<OrderItemExtraDto> Extras { get; set; } = new List<OrderItemExtraDto>();
    }

    public class OrderItemExtraDto
    {
        public int Id { get; set; }
        public int ExtraId { get; set; }
        public string ExtraName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
