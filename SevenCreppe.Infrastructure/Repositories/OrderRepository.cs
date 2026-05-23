using Microsoft.EntityFrameworkCore;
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

        public async Task<Order?> GetOrderDetailsAsync(int orderId)
        {
            return await _context.Set<Order>()
                .Include(o => o.Area)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Variant)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Extras)
                        .ThenInclude(e => e.Extra)
                .AsSplitQuery()
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }

        public async Task<IEnumerable<Order>> GetUserOrdersAsync(
             string userId,
             OrderStatus? status = null)
        {
            return await _context.Set<Order>()
                .Include(o => o.Area)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Variant)
                .AsSplitQuery() // this `AsSplitQuery` is important to avoid cartesian explosion when including multiple collections
                .AsNoTracking()
                .Where(o =>
                    o.UserId == userId &&
                    (o.PaymentMethod == PaymentMethod.cash ||
                     o.PaymentStatus == PaymentStatus.Paid) &&
                    (!status.HasValue || o.Status == status.Value))
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }


    }
}
