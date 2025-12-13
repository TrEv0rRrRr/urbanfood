using EntityFrameworkCore.CreatedUpdatedDate.Extensions;
using Microsoft.EntityFrameworkCore;
using urbanfood.API.Operations.Domain.Model.Aggregate;
using urbanfood.API.Operations.Domain.Model.Entities;
using urbanfood.API.Operations.Domain.Model.ValueObjects;
using urbanfood.API.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;

namespace urbanfood.API.Shared.Infrastructure.Persistence.EFC.Configuration
{
    /// <summary>
    ///     Application database context for the Learning Center Platform
    /// </summary>
    /// <param name="options">
    ///     The options for the database context
    /// </param>
    public class AppDbContext(DbContextOptions options) : DbContext(options)
    {
        /// <summary>
        ///     On configuring the database context
        /// </summary>
        /// <remarks>
        ///     This method is used to configure the database context.
        ///     It also adds the created and updated date interceptor to the database context.
        /// </remarks>
        /// <param name="builder">
        ///     The option builder for the database context
        /// </param>
        protected override void OnConfiguring(DbContextOptionsBuilder builder)
        {
            builder.AddCreatedUpdatedInterceptor();
            base.OnConfiguring(builder);
        }

        /// <summary>
        ///     On creating the database model
        /// </summary>
        /// <remarks>
        ///     This method is used to create the database model for the application.
        /// </remarks>
        /// <param name="builder">
        ///     The model builder for the database context
        /// </param>
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            var customers = new[]
            {
                new Customer(1, "Carla", "Rojas", DeliveryZone.LIMA_NORTE),
                new Customer(2, "Luis", "Gutiérrez", DeliveryZone.LIMA_OESTE),
                new Customer(3, "Ana", "Torres", DeliveryZone.CALLAO)
            };

            builder.Entity<Customer>().HasData(customers);

            builder.Entity<Customer>(entity =>
            {
                entity.Property(c => c.DeliveryZone).HasConversion<string>();
            });

            builder.Entity<Delivery>(entity =>
            {
                entity.HasOne<Customer>().WithMany().HasForeignKey(d => d.CustomerId).IsRequired();
            });
            
            // Publishing Context
            // builder.ApplyPublishingConfiguration();

            // Profiles Context
            // builder.ApplyProfilesConfiguration();

            // IAM Context
            // builder.ApplyIamConfiguration();

            // General Naming Convention for the database objects
            builder.UseSnakeCaseNamingConvention();
        }
    }
}