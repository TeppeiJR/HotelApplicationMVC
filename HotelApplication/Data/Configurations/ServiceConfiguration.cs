using HotelApplication.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelApplication.Data.Configurations
{
    public class ServiceConfiguration : IEntityTypeConfiguration<Service>
    {
        public void Configure(EntityTypeBuilder<Service> builder)
        {
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Name).IsRequired().HasMaxLength(100);
            builder.Property(s => s.Price).HasPrecision(9, 2).IsRequired();

            builder.HasData(
                new Service { Id = 1, Name = "Сніданок", Price = 250, Description = "Шведський стіл" },
                new Service { Id = 2, Name = "WiFi Premium", Price = 100, Description = "Високошвидкісний інтернет" },
                new Service { Id = 3, Name = "Додаткове прибирання", Price = 300 }
            );
        }
    }
}
