namespace HotelApplication.Models.Dtos.Booking
{
    public class BookingDto
    {
        public int Id { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int TotalNights { get; set; }
        public decimal TotalPrice { get; set; }

        public bool IsPaid { get; set; } 
        public bool IsCancelled { get; set; } 
        public string GuestEmail { get; set; } = string.Empty;
        public string GuestName { get; set; } = string.Empty;
        public string GuestPhone { get; set; } = string.Empty;
        public decimal RoomPricePerNight { get; set; }
        public string RoomInfo { get; set; } = string.Empty;

        public List<ServiceItemDto> Services { get; set; } = new();
    }
}
