using SevenCreepe.Domain;
using SevenCreepe.Domain.Repositories;
using SevenCreppe.Infrastructure.Persistence.Context;

namespace SevenCreppe.Infrastructure.Repositories
{
    public class ProductRepository : GenericRepository<Product, int>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context)
        {
        }
    }
}
