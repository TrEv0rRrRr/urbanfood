using urbanfood.API.Operations.Domain.Model.Commands;
using urbanfood.API.Operations.Interfaces.REST.Resources;

namespace urbanfood.API.Operations.Interfaces.REST.Transform
{
    /// <summary>
    /// Assembler to create a CreateDeliveryCommand from a resource
    /// </summary>
    /// <remarks>Author: Valentino Solis</remarks>
    public static class CreateDeliveryCommandFromResourceAssembler
    {
        /// <summary>
        /// Create a CreateDeliveryCommand from a resource
        /// </summary>
        /// <param name="resource">The <see cref="CreateDeliveryResource"/> resource to create the command from</param>
        /// <returns>The <see cref="CreateDeliveryCommand"/> command created from the resource</returns>
        public static CreateDeliveryCommand ToCommandFromResource(CreateDeliveryResource resource, int riderId)
        {
            return new CreateDeliveryCommand(resource.CustomerId, riderId, resource.State);
        }
    }
}