using urbanfood.API.Logistics.Domain.Model.Aggregate;
using urbanfood.API.Shared.Domain.Repositories;

namespace urbanfood.API.Logistics.Domain.Repositories
{
    /// <summary>
    /// Represents the rider repository
    /// </summary>
    /// <remarks>Author: Valentino Solis</remarks>
    public interface IRiderRepository : IBaseRepository<Rider>
    {
        /// <summary>
        /// Finds a rider by its vehicle plate
        /// </summary>
        /// <param name="VehiclePlate"></param>
        /// <returns>A rider entity if the given properties are correct</returns>
        Task<Rider?> FindRiderByVehiclePlateAsync(string vehiclePlate);

        Task<bool> ExistsARiderByVehiclePlateAsync(string vehiclePlate);

        Task<bool> IsRiderActiveByIdAsync(int riderId);
    }
}