using urbanfood.API.Operations.Domain.Model.Aggregate;
using urbanfood.API.Operations.Domain.Model.Queries;

namespace urbanfood.API.Operations.Domain.Services
{
    /// <summary>
    /// Represents the Delivery Query Service
    /// </summary>
    /// <remarks>Author: Valentino Solis</remarks>
    public interface IDeliveryQueryService
    {
        /// <summary>
        /// Handles the get delivery by customer id and delivery state query
        /// </summary>
        /// <param name="query">The <see cref="GetActiveDeliveryByCustomerIdQuery"/> query</param>
        /// <returns>A <see cref="Delivery"/> entity</returns>
        Task<IEnumerable<Delivery?>> Handle(GetActiveDeliveryByCustomerIdQuery query);
    }
}