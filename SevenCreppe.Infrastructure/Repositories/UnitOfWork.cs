using Microsoft.EntityFrameworkCore.Storage;
using SevenCreepe.Domain;
using SevenCreepe.Domain.Repositories;
using SevenCreppe.Infrastructure.Persistence.Context;

namespace SevenCreppe.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private IDbContextTransaction? _transaction;

        public IProductRepository Products { get; }
        public ICategoryRepository Categories { get; }
        public IOrderRepository Orders { get; }
        public ICartRepository Carts { get; }

        public IOrderItemRepository OrderItems { get; }
        public IOrderItemExtraRepository OrderItemExtras { get; }
        public IAreaRepository Areas { get; }

        public IProductVariantRepository ProductVariants { get; }

        public ICartItemRepository CartItems { get; }

        public IExtraRepository Extras { get; }


        public UnitOfWork(AppDbContext context,
            IProductRepository products,
            ICategoryRepository categories,
            IOrderRepository orders,
            ICartRepository carts,
            IOrderItemRepository orderItems,
            IOrderItemExtraRepository orderItemExtras,
            IAreaRepository areas,
            IProductVariantRepository productVariants,
            ICartItemRepository cartItems,
            IExtraRepository extras)
        {
            _context = context;
            Products = products;
            Categories = categories;
            Orders = orders;
            Carts = carts;
            CartItems = cartItems;
            Extras = extras;
            OrderItems = orderItems;
            OrderItemExtras = orderItemExtras;
            Areas = areas;
            ProductVariants = productVariants;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction == null)
                throw new InvalidOperationException("No transaction started.");

            try
            {
                //await _context.SaveChangesAsync();
                await _transaction.CommitAsync();
            }
            catch
            {
                await RollbackTransactionAsync();
                throw;
            }
            finally
            {
                if (_transaction != null)
                {
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction == null)
                return;

            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }

        public async ValueTask DisposeAsync()
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
            }
            // context is usually disposed by the DI container if it's scoped, 
            // but we can call it here to be safe if this UoW is disposed manually.
            await _context.DisposeAsync();
        }
    }
}
