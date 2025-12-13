using urbanfood.API.Logistics.Domain.Model.Aggregate;
using urbanfood.API.Logistics.Interfaces.REST.Resources;

namespace urbanfood.API.Logistics.Interfaces.REST.Transform
{
    /// <summary>
    /// Assembler class to convert a rider entity to rider resource
    /// </summary>
    /// <remarks>Author: Valentino Soli</remarks>
    public static class RiderResourceFromEntityAssembler
    {
        /// <summary>
        /// Convert rider entity to rider resource
        /// </summary>
        /// <param name="entity"><see cref="Rider"/> entity to convert</param>
        /// <returns><see cref="RiderResource"/> converted from <see cref="Rider"/> entity</returns>
        public static RiderResource ToResourceFromEntity(Rider entity)
        {
            return new RiderResource(entity.Id, entity.Plate, entity.IsAvailable, entity.DeliveryZone);
        }
    }
}