using SevenCreepe.Domain;
using System.Linq.Expressions;

namespace SevenCreepe.Domain.Repositories
{
    public interface IProductRepository : IGenericRepository<Product, int>
    {
        Task<IEnumerable<Product>> GetProductsByCategoryIdAsync(
            int categoryId,
            string? sortBy = null,
            bool isDescending = false,
            bool trackChanges = false,
            params Expression<Func<Product, object>>[] includes);
    }
}
