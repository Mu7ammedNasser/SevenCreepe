using SevenCreepe.Domain;
using SevenCreepe.Domain.Repositories;
using SevenCreppe.Infrastructure.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SevenCreppe.Infrastructure.Repositories
{
    public class ProductVariantRepository : GenericRepository<ProductVariant, int> , IProductVariantRepository
    {
        public ProductVariantRepository(AppDbContext context) : base(context)
        {
            
        }
    }
}
