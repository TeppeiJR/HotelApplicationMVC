using System.ComponentModel.DataAnnotations;

namespace HotelApplication.Models.Entities
{
    public class Guest
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        public List<Booking> Bookings { get; set; } = [];
    }
}
