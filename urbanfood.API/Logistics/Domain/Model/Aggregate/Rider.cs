using System.ComponentModel.DataAnnotations.Schema;
using urbanfood.API.Logistics.Domain.Model.Commands;
using urbanfood.API.Logistics.Domain.Model.ValueObjects;

namespace urbanfood.API.Logistics.Domain.Model.Aggregate
{
    /// <summary>
    /// Rider aggregate root entity
    /// </summary>
    /// <remarks>Author: Valentino Solis</remarks>
    public partial class Rider(CreateRiderCommand command)
    {
        public int Id { get; }
        [Column("VehiclePlate")]
        public string Plate { get; private set; } = VehiclePlate.Create(command.VehiclePlate).Plate;

        public bool IsAvailable { get; private set; } = command.IsAvailable;

        public DeliveryZone DeliveryZone { get; private set; } = command.DeliveryZone;
    }
}