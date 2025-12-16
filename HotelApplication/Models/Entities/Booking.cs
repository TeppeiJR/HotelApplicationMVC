using System.ComponentModel.DataAnnotations;

namespace HotelApplication.Models.Entities
{
    public class Booking
    {
        public int Id { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public decimal TotalPrice { get; set; }
        public bool IsPaid { get; set; }
        public bool IsCancelled { get; set; }

        public int GuestId { get; set; }
        public Guest Guest { get; set; } = null!;
        public int RoomId { get; set; }
        public Room Room { get; set; } = null!;
        public List<BookingService> BookingServices { get; set; } = [];
    }
}
