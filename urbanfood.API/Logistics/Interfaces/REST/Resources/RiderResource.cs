using urbanfood.API.Logistics.Domain.Model.ValueObjects;

namespace urbanfood.API.Logistics.Interfaces.REST.Resources
{
    /// <summary>
    /// Represents a rider resource
    /// </summary>
    /// <param name="Id">The rider id</param>
    /// <param name="VehiclePlate">The rider's vehicle plate</param>
    /// <param name="IsAvailable">The availability of the rider</param>
    /// <param name="DeliveryZone">The delivery zone of the rider</param>
    /// <remarks>Author: Valentino Solis</remarks>
    public record RiderResource(int Id, string VehiclePlate, bool IsAvailable, DeliveryZone DeliveryZone)
    {
    }
}