using SevenCrepee.Application.DTOs;

namespace SevenCrepee.Application.Abstraction
{
    public interface ICartService
    {
        Task<GeneralResult<CartDto>> GetCartAsync(string userId);
        Task<GeneralResult<CartDto>> AddToCartAsync(string userId, AddToCartRequest request);
        Task<GeneralResult<CartDto>> UpdateCartItemAsync(string userId, int cartItemId, UpdateCartItemRequest request);
        Task<GeneralResult> RemoveFromCartAsync(string userId, int productId);
        Task<GeneralResult> ClearCartAsync(string userId);
    }
}
