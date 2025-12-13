using urbanfood.API.Logistics.Domain.Model.Aggregate;
using urbanfood.API.Logistics.Domain.Model.Commands;
using urbanfood.API.Logistics.Domain.Repositories;
using urbanfood.API.Logistics.Domain.Services;
using urbanfood.API.Shared.Domain.Model.Exceptions;
using urbanfood.API.Shared.Domain.Repositories;

namespace urbanfood.API.Logistics.Application.Internal.CommandServices
{
    /// <summary>
    /// Represents the rider command service
    /// </summary>
    /// <remarks>Author: Valentino Solis</remarks>
    public class RiderCommandService(IRiderRepository repo, IUnitOfWork unitOfWork) : IRiderCommandService
    {
        /// <inheritdoc />
        public async Task<Rider?> Handle(CreateRiderCommand command)
        {
            if (await repo.ExistsARiderByVehiclePlateAsync(command.VehiclePlate))
            {
                throw new BusinessRuleException("A rider with this vehicle plate already exists.");
            }

            var rider = new Rider(command);

            await repo.AddAsync(rider);

            await unitOfWork.CompleteAsync();

            return rider;
        }
    }
}