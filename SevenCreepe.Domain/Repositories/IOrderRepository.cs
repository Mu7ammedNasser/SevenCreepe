
using System.Threading.Tasks;

namespace SevenCreepe.Domain.Repositories
{
    public interface IOrderRepository : IGenericRepository<Order, int>
    {
        Task<Order?> GetOrderDetailsAsync(int orderId);
        Task<IEnumerable<Order>> GetUserOrdersAsync(string userId, OrderStatus? status);
    }
}
