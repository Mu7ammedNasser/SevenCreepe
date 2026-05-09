using SevenCreepe.Domain;
using SevenCreepe.Domain.Repositories;
using SevenCreppe.Infrastructure.Persistence.Context;

namespace SevenCreppe.Infrastructure.Repositories
{
    public class OrderRepository : GenericRepository<Order, int>, IOrderRepository
    {
        public OrderRepository(AppDbContext context) : base(context)
        {
        }
    }
}
