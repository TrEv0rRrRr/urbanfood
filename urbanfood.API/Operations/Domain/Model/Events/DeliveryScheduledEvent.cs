using urbanfood.API.Shared.Domain.Model.Events;

namespace urbanfood.API.Operations.Domain.Model.Events
{
    public class DeliveryScheduledEvent(int DeliveryId, int CustomerId, int RiderId) : IEvent
    {
        public int DeliveryId { get; } = DeliveryId;
        public int CustomerId { get; } = CustomerId;
        public int RiderId { get; } = RiderId;
    }
}