using System.ComponentModel.DataAnnotations;

namespace HotelApplication.Models.Entities
{
    public enum RoomType { Standard, Double, Deluxe, Suite, Presidential }
    public enum RoomStatus { Available, Booked, Occupied, Maintenance, Cleaning }
    public class Room
    {
        public int Id { get; set; }
        public int RoomNumber { get; set; }
        public RoomType Type { get; set; }
        public decimal PricePerNight { get; set; }
        public RoomStatus Status { get; set; }
        public int Capacity { get; set; }
        public string? Description { get; set; }
        public string? Image { get; set; }
        public bool HasWifi { get; set; }
        public bool HasAC { get; set; }
        public List<Booking> Bookings { get; set; } = [];
    }
}
