using urbanfood.API.Operations.Domain.Model.Aggregate;
using urbanfood.API.Operations.Domain.Model.Queries;
using urbanfood.API.Operations.Domain.Repositories;
using urbanfood.API.Operations.Domain.Services;

namespace urbanfood.API.Operations.Application.Internal.QueryServices
{
    /// <summary>
    /// Represents the delivery query service 
    /// </summary>
    /// <remarks>Author: Valentino Solis</remarks>
    public class DeliveryQueryService(IDeliveryRepository repo) : IDeliveryQueryService
    {
        /// <inheritdoc />
        public async Task<IEnumerable<Delivery?>> Handle(GetActiveDeliveryByCustomerIdQuery query)
        {
            return await repo.FindActiveDeliveryByCustomerIdAsync(query.CustomerId);
        }
    }
}