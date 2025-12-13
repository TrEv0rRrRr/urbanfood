using urbanfood.API.Operations.Domain.Model.Aggregate;
using urbanfood.API.Operations.Domain.Model.Commands;

namespace urbanfood.API.Operations.Domain.Services
{
    /// <summary>
    /// Represents the delivery command service
    /// </summary>
    /// <remarks>Author: Valentino Solis</remarks>
    public interface IDeliveryCommandService
    {
        /// <summary>
        /// Handles the create delivery command
        /// </summary>
        /// <param name="command">The <see cref="CreateDeliveryCommand"/> command to handle.</param>
        /// <returns>The created <see cref="Delivery"/> entity</returns>
        /// <remarks>Author: Valentino Solis</remarks>
        Task<Delivery?> Handle(CreateDeliveryCommand command);
    }
}