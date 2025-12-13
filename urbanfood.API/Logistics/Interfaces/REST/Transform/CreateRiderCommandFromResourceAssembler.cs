using urbanfood.API.Logistics.Domain.Model.Commands;
using urbanfood.API.Logistics.Interfaces.REST.Resources;

namespace urbanfood.API.Logistics.Interfaces.REST.Transform
{
    /// <summary>
    /// Assembler class to convert a CreateRiderResource to CreateRiderCommand
    /// </summary>
    public static class CreateRiderCommandFromResourceAssembler
    {
        /// <summary>
        /// Create a CreateRiderCommand from a resource
        /// </summary>
        /// <param name="resource">The <see cref="CreateRiderResource"/> to create the command from</param>
        /// <returns>The <see cref="CreateDeliveryCommand"/> created from the resource</returns>
        public static CreateRiderCommand ToCommandFromResource(CreateRiderResource resource)
        {
            return new CreateRiderCommand(resource.VehiclePlate, resource.IsAvailable, resource.DeliveryZone);
        }
    }
}