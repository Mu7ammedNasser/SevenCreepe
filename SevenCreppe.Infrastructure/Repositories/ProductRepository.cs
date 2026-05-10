using Microsoft.EntityFrameworkCore;
using SevenCreepe.Domain;
using SevenCreepe.Domain.Repositories;
using SevenCreppe.Infrastructure.Persistence.Context;
using System.Linq.Expressions;

namespace SevenCreppe.Infrastructure.Repositories
{
    public class ProductRepository : GenericRepository<Product, int>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryIdAsync(int categoryId, string? sortBy = null, bool isDescending = false, bool trackChanges = false, params Expression<Func<Product, object>>[] includes)
        {
            IQueryable<Product> query = _context.Products;
            // Tracking
            if(!trackChanges)
            {
                query = query.AsNoTracking();
            }

            // Filtering by category
            query = query.Where(p => p.CategoryId == categoryId);

            // Including related entities
            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            // Sorting
            query = sortBy?.ToLower() switch
            {
                "nameen" => isDescending ? query.OrderByDescending(p => p.NameEn) : query.OrderBy(p => p.NameEn),
                "namear" => isDescending ? query.OrderByDescending(p => p.NameAr) : query.OrderBy(p => p.NameAr),
                "price" => isDescending ? query.OrderByDescending(p => p.BasePrice) : query.OrderBy(p => p.BasePrice),
                _ => query.OrderBy(p => p.Id)
            };

            return await query.ToListAsync();
        }
    }
}
