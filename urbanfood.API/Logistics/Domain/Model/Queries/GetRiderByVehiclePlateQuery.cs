namespace urbanfood.API.Logistics.Domain.Model.Queries
{
    /// <summary>
    /// Query to retrieve a rider by its vehicle plate
    /// </summary>
    /// <param name="VehiclePlate">The vehicle plate</param>
    /// <remarks>Author: Valentino Solis</remarks>
    public record GetRiderByVehiclePlateQuery(string VehiclePlate)
    {
    }
}