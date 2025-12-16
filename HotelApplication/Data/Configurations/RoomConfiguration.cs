using HotelApplication.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelApplication.Data.Configurations
{
    public class RoomConfiguration : IEntityTypeConfiguration<Room>
    {
        public void Configure(EntityTypeBuilder<Room> builder)
        {
            builder.HasKey(r => r.Id);

            builder.HasIndex(x => x.RoomNumber).IsUnique();

            builder.Property(r => r.PricePerNight).HasPrecision(9, 2).IsRequired();
            builder.Property(r => r.Description).HasMaxLength(500);

            builder.Property(r => r.Type).HasConversion<string>();
            builder.Property(r => r.Status).HasConversion<string>();

            builder.HasMany(r => r.Bookings)
                   .WithOne(b => b.Room)
                   .HasForeignKey(b => b.RoomId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                 new Room
                 {
                     Id = 1,
                     RoomNumber = 101,
                     Type = RoomType.Standard,
                     PricePerNight = 1200,
                     Status = RoomStatus.Available,
                     Capacity = 2,
                     Description = "Затишний стандартний номер",
                     HasWifi = true,
                     HasAC = true
                 },
                 new Room
                 {
                     Id = 2,
                     RoomNumber = 205,
                     Type = RoomType.Deluxe,
                     PricePerNight = 2500,
                     Status = RoomStatus.Available,
                     Capacity = 2,
                     Description = "Просторий номер з видом на парк",
                     HasWifi = true,
                     HasAC = true
                 }
             );
        }
    }
}
