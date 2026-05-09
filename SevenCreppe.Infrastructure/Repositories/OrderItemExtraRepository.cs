using SevenCreepe.Domain;
using SevenCreepe.Domain.Repositories;
using SevenCreppe.Infrastructure.Persistence.Context;

namespace SevenCreppe.Infrastructure.Repositories
{
    public class OrderItemExtraRepository : GenericRepository<OrderItemExtra, int>, IOrderItemExtraRepository
    {
        public OrderItemExtraRepository(AppDbContext context) : base(context)
        {
        }
    }
}
