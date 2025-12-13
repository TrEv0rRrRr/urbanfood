using urbanfood.API.Logistics.Domain.Model.Aggregate;
using urbanfood.API.Logistics.Domain.Model.Queries;
using urbanfood.API.Logistics.Domain.Repositories;
using urbanfood.API.Logistics.Domain.Services;

namespace urbanfood.API.Logistics.Application.Internal.QueryServices
{
    /// <summary>
    /// Represents the rider query service
    /// </summary>
    /// <remarks>Author: Valentino Solis</remarks>
    public class RiderQueryService(IRiderRepository repo) : IRiderQueryService
    {
        /// <inheritdoc />
        public Task<Rider?> Handle(GetRiderByVehiclePlateQuery query)
        {
            return repo.FindRiderByVehiclePlateAsync(query.VehiclePlate);
        }

        /// <inheritdoc />
        public Task<Rider?> Handle(GetRiderByIdQuery query)
        {
            return repo.FindByIdAsync(query.Id);
        }

        /// <inheritdoc />
        public Task<bool> Handle(IsRiderActiveByIdQuery query)
        {
            return repo.IsRiderActiveByIdAsync(query.RiderId);
        }
    }
}