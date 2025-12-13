using System.ComponentModel.DataAnnotations.Schema;
using urbanfood.API.Logistics.Domain.Model.Commands;
using urbanfood.API.Logistics.Domain.Model.ValueObjects;

namespace urbanfood.API.Logistics.Domain.Model.Aggregate
{
    /// <summary>
    /// Rider aggregate root entity
    /// </summary>
    /// <remarks>Author: Valentino Solis</remarks>
    public partial class Rider
    {
        public int Id { get; }
        [Column("VehiclePlate")]
        public string Plate { get; private set; }

        public bool IsAvailable { get; private set; }

        public DeliveryZone DeliveryZone { get; private set; }

        protected Rider() { } // Empty for EF Core

        public Rider(CreateRiderCommand command)
        {
            Plate = VehiclePlate.Create(command.VehiclePlate).Plate;
            IsAvailable = command.IsAvailable;
            DeliveryZone = command.DeliveryZone;
        }
    }
}