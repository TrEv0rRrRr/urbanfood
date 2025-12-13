using urbanfood.API.Logistics.Domain.Model.Aggregate;
using urbanfood.API.Logistics.Domain.Model.Queries;

namespace urbanfood.API.Logistics.Domain.Services
{
    /// <summary>
    /// Represents the rider query service
    /// </summary>
    /// <remarks>Author: Valentino Solis</remarks>
    public interface IRiderQueryService
    {
        /// <summary>
        /// Handles the get rider by vehicle plate query
        /// </summary>
        /// <param name="query"><see cref="GetRiderByVehiclePlateQuery"/></param>
        /// <returns>A rider entity if found otherwise null</returns>
        Task<Rider?> Handle(GetRiderByVehiclePlateQuery query);

        /// <summary>
        /// Handles the get rider by id query
        /// </summary>
        /// <param name="query"><see cref="GetRiderByIdQuery"/></param>
        /// <returns>A rider entity if found, otherwise null</returns>
        Task<Rider?> Handle(GetRiderByIdQuery query);

        /// <summary>
        /// Handles the is rider active by id query
        /// </summary>
        /// <param name="query">The <see cref="IsRiderActiveByIdQuery"/></param>
        /// <returns>True if the rider is active, otherwise null</returns>
        Task<bool> Handle(IsRiderActiveByIdQuery query);
    }
}