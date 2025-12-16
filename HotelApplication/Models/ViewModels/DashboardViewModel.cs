using HotelApplication.Models.Dtos.Booking;

namespace HotelApplication.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalRooms { get; set; }
        public int AvailableRooms { get; set; }
        public int OccupiedRooms { get; set; }
        public int TotalGuests { get; set; }

        public int TodayCheckIns { get; set; }
        public int TodayCheckOuts { get; set; }

        public decimal MonthlyRevenue { get; set; }

        public IEnumerable<BookingDto> RecentBookings { get; set; } = new List<BookingDto>();
    }
}
