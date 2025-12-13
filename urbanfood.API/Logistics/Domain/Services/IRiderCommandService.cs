using urbanfood.API.Logistics.Domain.Model.Aggregate;
using urbanfood.API.Logistics.Domain.Model.Commands;

namespace urbanfood.API.Logistics.Domain.Services
{
    /// <summary>
    /// Represents the rider command service
    /// </summary>
    /// <remarks>Author: Valentino Solis</remarks>
    public interface IRiderCommandService
    {
        /// <summary>
        /// Handles the create rider command
        /// </summary>
        /// <param name="command">The <see cref="CreateRiderCommand"/></param>
        /// <returns>The created <see cref="Rider"/> entity</returns>
        Task<Rider?> Handle(CreateRiderCommand command);
    }
}