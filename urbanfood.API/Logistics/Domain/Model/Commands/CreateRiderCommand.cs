using urbanfood.API.Logistics.Domain.Model.ValueObjects;

namespace urbanfood.API.Logistics.Domain.Model.Commands
{
    public record CreateRiderCommand(string VehiclePlate, bool IsAvailable, DeliveryZone DeliveryZone)
    {
    }
}