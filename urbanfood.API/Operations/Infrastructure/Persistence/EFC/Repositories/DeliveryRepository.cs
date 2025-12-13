using Microsoft.EntityFrameworkCore;
using urbanfood.API.Operations.Domain.Model.Aggregate;
using urbanfood.API.Operations.Domain.Model.ValueObjects;
using urbanfood.API.Operations.Domain.Repositories;
using urbanfood.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using urbanfood.API.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace urbanfood.API.Operations.Infrastructure.Persistence.EFC.Repositories
{
    /// <summary>
    /// Represents the delivery repository
    /// </summary>
    /// <param name="context">
    ///     The <see cref="AppDbContext" /> to use.
    /// </param>
    /// <remarks>Author: Valentino Solis</remarks>
    public class DeliveryRepository(AppDbContext context) : BaseRepository<Delivery>(context), IDeliveryRepository
    {
        /// <inheritdoc />
        public async Task<IEnumerable<Delivery>> FindActiveDeliveryByCustomerIdAsync(int CustomerId)
        {
            return await Context.Set<Delivery>()
                .Where(delivery => delivery.CustomerId == CustomerId && delivery.State == DeliveryState.SCHEDULED)
                .ToListAsync();
        }

        /// <inheritdoc />
        public async Task<bool> ExistsAnActiveDeliveryByCustomerIdAsync(int CustomerId)
        {
            return await Context.Set<Delivery>()
                .AnyAsync(delivery => delivery.CustomerId == CustomerId && delivery.State == DeliveryState.SCHEDULED);
        }

        /// <inheritdoc />
        public new async Task<Delivery?> FindByIdAsync(int id)
        {
            return await Context.Set<Delivery>()
                .FirstOrDefaultAsync(delivery => delivery.Id == id);
        }

        /// <inheritdoc />
        public new async Task<IEnumerable<Delivery>> ListAsync()
        {
            return await Context.Set<Delivery>()
                .ToListAsync();
        }
    }
}