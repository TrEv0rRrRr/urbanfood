using urbanfood.API.Operations.Domain.Model.ValueObjects;

namespace urbanfood.API.Operations.Domain.Model.Queries
{

    /// <summary>
    /// Represents a query to get a delivery by customerId and its delivery state
    /// </summary>
    /// <param name="CustomerId">The customer</param>
    /// <param name="DeliveryStates">The delivery state</param>
    /// <remarks>Author: Valentino Solis</remarks>
    public record GetDeliveryByCustomerIdAndDeliveryState(int CustomerId, DeliveryState DeliveryStates)
    {
    }
}