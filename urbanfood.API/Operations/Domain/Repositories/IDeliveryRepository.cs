using urbanfood.API.Operations.Domain.Model.Aggregate;
using urbanfood.API.Operations.Domain.Model.ValueObjects;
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
        /// Finds a delivery by its customer id and delivery state asynchronously
        /// </summary>
        /// <param name="CustomerId">The customer id</param>
        /// <param name="DeliveryState">The delivery state</param>
        /// <returns>A collection of deliveries if the given properties are correct</returns>
        Task<IEnumerable<Delivery>> FindByCustomerIdAndDeliveryStateAsync(int CustomerId, DeliveryState DeliveryState);

        Task<bool> ExistsByCustomerIdAndDeliveryStateAsync(int CustomerId, DeliveryState DeliveryState);
    }
}