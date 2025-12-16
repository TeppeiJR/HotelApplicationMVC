using HotelApplication.Models.Dtos.Booking;

namespace HotelApplication.Models.ViewModels
{
    public class UserProfileViewModel
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public int Age { get; set; }

        public IEnumerable<BookingDto> BookingHistory { get; set; } = new List<BookingDto>();
    }
}
