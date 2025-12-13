using urbanfood.API.Operations.Domain.Model.Commands;
using urbanfood.API.Operations.Domain.Model.ValueObjects;

namespace urbanfood.API.Operations.Domain.Model.Aggregate
{

    /// <summary>
    /// Delivery aggregate root entity
    /// </summary>
    /// <remarks>Author: Valentino Solis</remarks>
    public partial class Delivery(CreateDeliveryCommand command)
    {
        public int Id { get; }
        public int CustomerId { get; private set; } = command.CustomerId;
        public int RiderId { get; private set; } = command.RiderId;
        public DateTime ScheduledAt { get; }
        public DeliveryState State { get; private set; } = command.State;
    }
}