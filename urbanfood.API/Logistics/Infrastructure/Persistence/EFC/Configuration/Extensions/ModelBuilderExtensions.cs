using Microsoft.EntityFrameworkCore;
using urbanfood.API.Logistics.Domain.Model.Aggregate;

namespace urbanfood.API.Logistics.Infrastructure.Persistence.EFC.Configuration.Extensions
{
    public static class ModelBuilderExtensions
    {
        public static void ApplyLogisticsConfiguration(this ModelBuilder builder)
        {
            builder.Entity<Rider>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Id).IsRequired().ValueGeneratedOnAdd();
                entity.Property(r => r.Plate).IsRequired().HasMaxLength(8);
                entity.Property(r => r.IsAvailable).IsRequired();
                entity.Property(r => r.DeliveryZone).IsRequired().HasConversion<string>();
            });
        }
    }
}