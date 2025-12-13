using urbanfood.API.Operations.Domain.Model.Aggregate;
using urbanfood.API.Shared.Domain.Repositories;

namespace urbanfood.API.Operations.Domain.Repositories
{
    /// <summary>
    /// Represents the Delivery Repository
    /// </summary>
    /// <remarks>Author: Valentino Solis</remarks>
    public interface IDeliveryRepository : IBaseRepository<Delivery>
    {
        /// <summary>
        /// Finds an active delivery by the customer's id
        /// </summary>
        /// <param name="CustomerId">The customer id</param>
        /// <returns>A <see cref="Delivery"/> entity if found, otherwise null</returns>
        Task<Delivery?> FindActiveDeliveryByCustomerIdAsync(int CustomerId);

        Task<bool> ExistsAnActiveDeliveryByCustomerIdAsync(int CustomerId);
    }
}