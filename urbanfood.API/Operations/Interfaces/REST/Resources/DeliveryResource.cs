using urbanfood.API.Operations.Domain.Model.ValueObjects;

namespace urbanfood.API.Operations.Interfaces.REST.Resources
{
    /// <summary>
    /// Delivery resource
    /// </summary>
    /// <param name="Id">The delivery id</param>
    /// <param name="CustomerId">The customer id</param>
    /// <param name="RiderId">The rider id</param>
    /// <param name="ScheduledAt">The scheduled date</param>
    /// <param name="State">The state of the delivery</param>
    /// <remarks>Author: Valentino Solis</remarks>
    public record DeliveryResource(int Id, int CustomerId, int RiderId, DateTime? ScheduledAt, DeliveryState State)
    {
    }
}