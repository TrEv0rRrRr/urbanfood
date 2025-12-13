namespace urbanfood.API.Logistics.Interfaces.ACL
{
    /// <summary>
    /// Facade for the Logistics context
    /// </summary>
    public interface ILogisticsContextFacade
    {
        /// <summary>
        /// Determines whether a rider is available or not
        /// </summary>
        /// <param name="riderId">The rider id</param>
        /// <returns>True if the rider is available, otherwise false</returns>
        Task<bool> IsAvailable(int riderId);
    }
}