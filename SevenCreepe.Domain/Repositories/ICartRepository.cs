
using System.Threading.Tasks;

namespace SevenCreepe.Domain.Repositories
{
    public interface ICartRepository : IGenericRepository<Cart, int>
    {
        Task<Cart?> GetCartWithItemsAsync(string userId);
    }
}
