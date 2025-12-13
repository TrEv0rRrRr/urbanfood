using urbanfood.API.Logistics.Domain.Model.Queries;
using urbanfood.API.Logistics.Domain.Services;
using urbanfood.API.Logistics.Interfaces.ACL;

namespace urbanfood.API.Logistics.Application.ACL
{
    /// <summary>
    /// Facade for the Logistics context
    /// </summary>
    /// <remarks>Author: Valentino Solis</remarks>
    public class LogisticsContextFacade(IRiderQueryService service) : ILogisticsContextFacade
    {
        /// <inheritdoc />
        public async Task<bool> IsAvailable(int riderId)
        {
            var isRiderActiveByIdQuery = new IsRiderActiveByIdQuery(riderId);
            var isAvailable = await service.Handle(isRiderActiveByIdQuery);
            return isAvailable;
        }
    }
}