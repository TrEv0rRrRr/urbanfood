using urbanfood.API.Operations.Domain.Model.Commands;
using urbanfood.API.Operations.Domain.Model.ValueObjects;

namespace urbanfood.API.Operations.Domain.Model.Aggregate
{

    /// <summary>
    /// Delivery aggregate root entity
    /// </summary>
    /// <remarks>Author: Valentino Solis</remarks>
    public partial class Delivery
    {
        public int Id { get; }
        public int CustomerId { get; private set; }
        public int RiderId { get; private set; }
        public DateTime? ScheduledAt { get; private set; }
        public DeliveryState State { get; private set; }

        private void ValidateDate()
        {
            if (State == DeliveryState.SCHEDULED) ScheduledAt = DateTime.Now;
            else ScheduledAt = null;
        }

        protected Delivery() { } // Empty for EF Core

        public Delivery(CreateDeliveryCommand command)
        {
            CustomerId = command.CustomerId;
            RiderId = command.RiderId;
            State = command.State;
            ValidateDate();
        }
    }
}