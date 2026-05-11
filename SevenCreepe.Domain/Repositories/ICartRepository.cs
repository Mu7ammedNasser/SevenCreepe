
using System.Threading.Tasks;

namespace SevenCreepe.Domain.Repositories
{
    public interface ICartRepository : IGenericRepository<Cart, int>
    {
        Task<Cart?> GetCartWithItemsAsync(string userId);

        Task<Cart?> GetCartByUserIdAsync(string userId);

        Task ClearAsync(int cartId);
    }
}
