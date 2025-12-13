using urbanfood.API.Operations.Domain.Model.Aggregate;
using urbanfood.API.Operations.Interfaces.REST.Resources;

namespace urbanfood.API.Operations.Interfaces.REST.Transform
{
    /// <summary>
    /// Assembler class to convert a delivery entity to delivery resource
    /// </summary>
    /// <remarks>Author: Valentino Soli</remarks>
    public static class DeliveryResourceFromEntityAssembler
    {
        /// <summary>
        /// Convert delivery entity to delivery resource
        /// </summary>
        /// <param name="entity"><see cref="Delivery"/> entity to convert</param>
        /// <returns><see cref="DeliveryResource"/> converted from <see cref="Delivery"/> entity</returns>
        public static DeliveryResource ToResourceFromEntity(Delivery entity)
        {
            return new DeliveryResource(entity.Id, entity.CustomerId, entity.RiderId, entity.ScheduledAt, entity.State);
        }
    }
}