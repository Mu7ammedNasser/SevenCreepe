using SevenCreepe.Domain;
using System;
using System.Threading.Tasks;

namespace SevenCreepe.Domain.Repositories
{
    public interface IUnitOfWork : IAsyncDisposable
    {
        public IProductRepository Products { get; }
        public ICategoryRepository Categories { get; }
        public IOrderRepository Orders { get; }
        public ICartRepository Carts { get; }
        public ICartItemRepository CartItems { get; }
        public IExtraRepository Extras { get; }
        public IOrderItemRepository OrderItems { get; }
        public IOrderItemExtraRepository OrderItemExtras { get; }
        public IAreaRepository Areas { get; }
        public IProductVariantRepository ProductVariants { get; }



        Task<int> SaveChangesAsync();

        // Transaction methods
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
