using System.Threading.Tasks;
using SevenCrepee.Application.DTOs;
using SevenCreepe.Domain;

namespace SevenCrepee.Application.Abstraction
{
    public interface IOrderService
    {
        Task<GeneralResult<string>> PlaceOrderAsync(string userId, PlaceOrderDto placeOrderDto);
    }
}
