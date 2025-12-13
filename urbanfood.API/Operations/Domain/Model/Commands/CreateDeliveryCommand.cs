using urbanfood.API.Operations.Domain.Model.ValueObjects;

namespace urbanfood.API.Operations.Domain.Model.Commands
{
    /// <summary>
    /// Command to create a delivery
    /// </summary>
    /// <remarks>Author: Valentino Solis</remarks>
    public record CreateDeliveryCommand(int CustomerId, int RiderId, DeliveryState State)
    {
    }
}