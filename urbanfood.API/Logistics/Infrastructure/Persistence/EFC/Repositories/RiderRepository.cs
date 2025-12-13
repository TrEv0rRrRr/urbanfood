using Microsoft.EntityFrameworkCore;
using urbanfood.API.Logistics.Domain.Model.Aggregate;
using urbanfood.API.Logistics.Domain.Repositories;
using urbanfood.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using urbanfood.API.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace urbanfood.API.Logistics.Infrastructure.Persistence.EFC.Repositories
{
    /// <summary>
    /// Represents the rider repository
    /// </summary>
    /// <param name="context">
    ///     The <see cref="AppDbContext" /> to use.
    /// </param>
    /// <remarks>Author: Valentino Solis</remarks>
    public class RiderRepository(AppDbContext context) : BaseRepository<Rider>(context), IRiderRepository
    {
        /// <inheritdoc/>
        public async Task<Rider?> FindRiderByVehiclePlateAsync(string VehiclePlate)
        {
            return await Context.Set<Rider>().FirstOrDefaultAsync(r => r.Plate == VehiclePlate);
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsARiderByVehiclePlateAsync(string VehiclePlate)
        {
            return await Context.Set<Rider>().AnyAsync(r => r.Plate == VehiclePlate);
        }

        public async Task<bool> IsRiderActiveByIdAsync(int riderId)
        {
            return await Context.Set<Rider>().AnyAsync(r => r.Id == riderId && r.IsAvailable == true);
        }
    }
}