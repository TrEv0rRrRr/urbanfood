using urbanfood.API.Operations.Domain.Model.ValueObjects;

namespace urbanfood.API.Operations.Interfaces.REST.Resources
{
    /// <summary>
    ///   Resource for creating a new delivery
    /// </summary>
    /// <param name="CustomerId">The customer id</param>
    /// <param name="RiderId">The rider id</param>
    /// <param name="State">The delivery state</param>
    /// <remarks>Author: Valentino Solis</remarks>
    public record CreateDeliveryResource(int CustomerId, int RiderId, DeliveryState State)
    {
    }
}