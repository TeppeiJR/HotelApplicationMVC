namespace HotelApplication.Models.Dtos.Booking
{
    public class BookingCreateDto
    {
        public DateTime CheckInDate { get; set; } = DateTime.Today;
        public DateTime CheckOutDate { get; set; } = DateTime.Today.AddDays(1);

        public int GuestId { get; set; }
        public int RoomId { get; set; }

        public List<int> ServiceIds { get; set; } = new();
    }
}
