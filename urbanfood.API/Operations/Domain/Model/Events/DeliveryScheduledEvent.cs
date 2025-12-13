using urbanfood.API.Operations.Domain.Model.ValueObjects;
using urbanfood.API.Shared.Domain.Model.Events;

namespace urbanfood.API.Operations.Domain.Model.Events
{
    public class DeliveryScheduledEvent(int DeliveryId, int CustomerId, int RiderId, DateTime ScheduledAt, DeliveryZone DeliveryZone, DateTime OccurredOn) : IEvent
    {
        public int DeliveryId { get; } = DeliveryId;
        public int CustomerId { get; } = CustomerId;
        public int RiderId { get; } = RiderId;
        public DateTime ScheduledAt { get; } = ScheduledAt;
        public DeliveryZone DeliveryZone { get; } = DeliveryZone;
        public DateTime OccurredOn { get; } = OccurredOn;
    }
}