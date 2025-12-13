using System.Text.RegularExpressions;
using urbanfood.API.Shared.Domain.Model.Exceptions;

namespace urbanfood.API.Logistics.Domain.Model.ValueObjects
{
    /// <summary>
    /// This VO represents the vehicle plate
    /// </summary>
    /// <remarks>Author: Valentino Solis</remarks>
    public sealed record VehiclePlate
    {
        private static readonly Regex vehiclePlateRegex = new(@"^[A-Z]{3}-\d{4}$");

        public string Plate { get; }

        private VehiclePlate(string vehiclePlate)
        {
            Plate = vehiclePlate;
        }

        public static VehiclePlate Create(string vehiclePlate)
        {
            if (string.IsNullOrWhiteSpace(vehiclePlate))
                throw new BusinessRuleException("Vehicle plate is required");

            if (!vehiclePlateRegex.IsMatch(vehiclePlate))
                throw new BusinessRuleException("Invalid vehicle plate format");

            return new VehiclePlate(vehiclePlate);
        }

        public override string ToString() => Plate;
    }
}