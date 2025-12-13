using urbanfood.API.Operations.Domain.Model.ValueObjects;

namespace urbanfood.API.Operations.Domain.Model.Entities
{
    /// <summary>
    /// This entity represents a Customer
    /// </summary>
    /// <remarks>Author: Valentino Solis</remarks>
    public class Customer(int Id, string FirstName, string LastName, DeliveryZone DeliveryZone)
    {
        public int Id { get; set; } = Id;
        public string FirstName { get; set; } = FirstName;
        public string LastName { get; set; } = LastName;
        public DeliveryZone DeliveryZone { get; set; } = DeliveryZone;
    }
}