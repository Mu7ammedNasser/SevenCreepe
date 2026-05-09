using SevenCreepe.Domain;
using SevenCreepe.Domain.Repositories;
using SevenCreppe.Infrastructure.Persistence.Context;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace SevenCreppe.Infrastructure.Repositories
{
    public class CartRepository : GenericRepository<Cart, int>, ICartRepository
    {
        public CartRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Cart?> GetCartWithItemsAsync(string userId)
        {
            return await _context.Set<Cart>()
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Extras)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }
    }
}
