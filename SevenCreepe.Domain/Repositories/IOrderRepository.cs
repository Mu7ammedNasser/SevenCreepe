
using System.Threading.Tasks;

namespace SevenCreepe.Domain.Repositories
{
    public interface IOrderRepository : IGenericRepository<Order, int>
    {
        Task<Order?> GetOrderDetailsAsync(int orderId);
    }
}
