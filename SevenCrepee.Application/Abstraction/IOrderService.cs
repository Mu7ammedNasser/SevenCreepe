using System.Collections.Generic;
using System.Threading.Tasks;
using SevenCrepee.Application.DTOs;
using SevenCreepe.Domain;

namespace SevenCrepee.Application.Abstraction
{
    public interface IOrderService
    {
        Task<GeneralResult<string>> PlaceOrderAsync(string userId, PlaceOrderDto placeOrderDto);
        Task<GeneralResult<IEnumerable<OrderResponseDto>>> GetAllOrdersAsync(OrderStatus? status = null);
        Task<GeneralResult<OrderDetailsDto>> GetOrderDetailsAsync(int orderId);
        Task<GeneralResult> UpdateOrderStatusAsync(int orderId, OrderStatus status);

        Task<GeneralResult<IEnumerable<OrderResponseDto>>> GetUserOrdersAsync(string userId, OrderStatus? status = null);   
    }
}
