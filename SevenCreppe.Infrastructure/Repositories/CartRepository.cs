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
        public CartRepository(AppDbContext context) : base(context) { }
       

        public async Task ClearAsync(int cartId)
        {
            var cart = await _context.Set<Cart>()
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.Id == cartId);
            if(cart is not null)
            {
                _context.Set<CartItem>()
                    .RemoveRange(cart.CartItems);
                await _context.SaveChangesAsync();
            }
        }

        //public async Task<Cart?> GetCartWithItemsAsync(string userId)
        //{
        //    return await _context.Set<Cart>()
        //        .Include(c => c.CartItems)
        //        .ThenInclude(ci => ci.Extras)
        //        .FirstOrDefaultAsync(c => c.UserId == userId);
        //}

        public async Task<Cart?> GetCartWithItemsAsync(string userId)
        {
            return await _context.Set<Cart>()
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)

                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Variant)

                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Extras)
                        .ThenInclude(cie => cie.Extra)

                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<Cart?> GetCartByUserIdAsync(string userId)
        {
            return await _context.Set<Cart>()
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }





    }
}
