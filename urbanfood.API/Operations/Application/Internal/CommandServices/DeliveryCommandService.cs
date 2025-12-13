using Cortex.Mediator;
using urbanfood.API.Operations.Domain.Model.Aggregate;
using urbanfood.API.Operations.Domain.Model.Commands;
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
    // , IMediator domainEventPublisher
    public class DeliveryCommandService(IDeliveryRepository repo, IUnitOfWork unitOfWork) : IDeliveryCommandService
    {
        /// <inheritdoc />
        public async Task<Delivery?> Handle(CreateDeliveryCommand command)
        {
            if (await repo.ExistsAnActiveDeliveryByCustomerIdAsync(command.CustomerId))
            {
                throw new BusinessRuleException("An active delivery already exists for this customer");
            }

            var delivery = new Delivery(command);
            await repo.AddAsync(delivery);
            await unitOfWork.CompleteAsync();
            return delivery;
        }
    }
}