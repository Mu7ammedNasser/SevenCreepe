using SevenCreepe.Domain;
using SevenCreepe.Domain.Repositories;
using SevenCreppe.Infrastructure.Persistence.Context;

namespace SevenCreppe.Infrastructure.Repositories
{
    internal class ExtraRepository : GenericRepository<Extra, int>, IExtraRepository
    {
        public ExtraRepository(AppDbContext context) : base(context)
        {
        }
    }
}
