using Microsoft.EntityFrameworkCore;
using urbanfood.API.Logistics.Domain.Model.Aggregate;
using urbanfood.API.Operations.Domain.Model.Aggregate;
using urbanfood.API.Operations.Domain.Model.Entities;
using urbanfood.API.Operations.Domain.Model.ValueObjects;

namespace urbanfood.API.Operations.Infrastructure.Persistence.EFC.Configuration.Extensions
{
    public static class ModelBuilderExtensions
    {
        public static void ApplyOperationConfiguration(this ModelBuilder builder)
        {
            // Operations Context
            var customers = new[]
{
                new Customer(1, "Carla", "Rojas", DeliveryZone.LIMA_NORTE),
                new Customer(2, "Luis", "Gutiérrez", DeliveryZone.LIMA_OESTE),
                new Customer(3, "Ana", "Torres", DeliveryZone.CALLAO)
            };

            builder.Entity<Customer>().HasData(customers);

            builder.Entity<Customer>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Id).IsRequired();
                entity.Property(c => c.FirstName).IsRequired();
                entity.Property(c => c.LastName).IsRequired();
                entity.Property(c => c.DeliveryZone).IsRequired().HasConversion<string>();
            });

            builder.Entity<Delivery>(entity =>
            {
                entity.HasOne<Customer>().WithMany().HasForeignKey(d => d.CustomerId).IsRequired();
                entity.HasKey(d => d.Id);
                entity.Property(d => d.Id).IsRequired().ValueGeneratedOnAdd();
                entity.Property(d => d.CustomerId).IsRequired();
                entity.Property(d => d.State).IsRequired().HasConversion<string>();
                entity.Property(d => d.RiderId).IsRequired();

                // TODO: Agregar lógica de relación con el aggregate Rider
                entity.HasOne<Rider>().WithMany().HasForeignKey(d => d.RiderId).IsRequired();
            });
        }
    }
}