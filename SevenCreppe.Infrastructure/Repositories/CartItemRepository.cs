using SevenCreepe.Domain;
using SevenCreppe.Infrastructure.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SevenCreppe.Infrastructure.Repositories
{
    internal class CartItemRepository : GenericRepository<CartItem , int>, ICartItemRepository
    {
        public CartItemRepository(AppDbContext context) : base(context)
        {
        }
    }
}
