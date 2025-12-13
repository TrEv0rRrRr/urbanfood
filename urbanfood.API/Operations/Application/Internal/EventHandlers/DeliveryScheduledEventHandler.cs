using urbanfood.API.Operations.Domain.Model.Events;
using urbanfood.API.Shared.Application.Internal.EventHandlers;

namespace urbanfood.API.Operations.Application.Internal.EventHandlers
{
    public class DeliveryScheduledEventHandler : IEventHandler<DeliveryScheduledEvent>
    {

        public Task Handle(DeliveryScheduledEvent domainEvent, CancellationToken cancellationToken)
        {
            return On(domainEvent);
        }

        private static Task On(DeliveryScheduledEvent domainEvent)
        {
            Console.WriteLine($"Delivery creado!: DeliveryId={domainEvent.DeliveryId}, CustomerId={domainEvent.CustomerId}, RiderId={domainEvent.RiderId}, ScheduledAt={domainEvent.ScheduledAt}, DeliveryZone={domainEvent.DeliveryZone}, OccurredOn={domainEvent.OccurredOn}");
            return Task.CompletedTask;
        }
    }
}