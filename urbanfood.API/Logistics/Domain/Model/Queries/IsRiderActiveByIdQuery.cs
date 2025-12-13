namespace urbanfood.API.Logistics.Domain.Model.Queries
{
    /// <summary>
    /// Query to determine the availability of a rider by it's id
    /// </summary>
    /// <param name="RiderId">The rider id</param>
    public record IsRiderActiveByIdQuery(int RiderId)
    {
    }
}