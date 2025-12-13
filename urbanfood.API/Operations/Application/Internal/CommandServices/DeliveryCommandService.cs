using Cortex.Mediator;
using urbanfood.API.Logistics.Interfaces.ACL;
using urbanfood.API.Operations.Domain.Model.Aggregate;
using urbanfood.API.Operations.Domain.Model.Commands;
using urbanfood.API.Operations.Domain.Model.Events;
using urbanfood.API.Operations.Domain.Model.ValueObjects;
using urbanfood.API.Operations.Domain.Repositories;
using urbanfood.API.Operations.Domain.Services;
using urbanfood.API.Shared.Domain.Model.Exceptions;
using urbanfood.API.Shared.Domain.Repositories;

namespace urbanfood.API.Operations.Application.Internal.CommandServices
{
    /// <summary>
    /// Represents the delivery command service
    /// </summary>
    /// <remarks>Author: Valentino Solis</remarks>
    public class DeliveryCommandService(IDeliveryRepository repo, IUnitOfWork unitOfWork, IMediator domainEventPublisher, ILogisticsContextFacade facade) : IDeliveryCommandService
    {
        /// <inheritdoc />
        public async Task<Delivery?> Handle(CreateDeliveryCommand command)
        {
            if (await repo.ExistsAnActiveDeliveryByCustomerIdAsync(command.CustomerId))
            {
                throw new BusinessRuleException("An active delivery already exists for this customer");
            }

            if (await facade.IsAvailable(command.RiderId) is false)
            {
                throw new BusinessRuleException("The rider is not available");
            }

            var delivery = new Delivery(command);

            if (delivery.State == DeliveryState.SCHEDULED)
            {
                await domainEventPublisher.PublishAsync(new DeliveryScheduledEvent(delivery.Id, delivery.CustomerId, delivery.RiderId));
            }
            await repo.AddAsync(delivery);
            await unitOfWork.CompleteAsync();
            return delivery;
        }
    }
}