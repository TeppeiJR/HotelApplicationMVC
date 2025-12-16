using HotelApplication.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelApplication.Data.Configurations
{
    public class GuestConfiguration : IEntityTypeConfiguration<Guest>
    {
        public void Configure(EntityTypeBuilder<Guest> builder)
        {
            builder.HasKey(g => g.Id);

            builder.Property(g => g.FirstName).IsRequired().HasMaxLength(50);
            builder.Property(g => g.LastName).IsRequired().HasMaxLength(50);
            builder.Property(g => g.Email).IsRequired().HasMaxLength(100);
            builder.Property(g => g.Phone).HasMaxLength(20);

            builder.HasMany(g => g.Bookings)      
                   .WithOne(b => b.Guest)         
                   .HasForeignKey(b => b.GuestId) 
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                new Guest
                {
                    Id = 1,
                    FirstName = "Василь",
                    LastName = "Петренко",
                    Age = 30,
                    Email = "vasul@gmail.com",
                    Phone = "+380501112233"
                },
                new Guest
                {
                    Id = 2,
                    FirstName = "Роман",
                    LastName = "Романенко",
                    Age = 25,
                    Email = "roman@test.com",
                    Phone = "+380679998877"
                }
            );
        }
    }
}
