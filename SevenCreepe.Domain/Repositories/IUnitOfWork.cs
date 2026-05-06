using System;
using System.Threading.Tasks;

namespace SevenCreepe.Domain.Repositories
{
    public interface IUnitOfWork : IAsyncDisposable
    {
       public IProductRepository Products { get; }
       public ICategoryRepository Categories { get; }

        Task<int> SaveChangesAsync();

        // Transaction methods
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
