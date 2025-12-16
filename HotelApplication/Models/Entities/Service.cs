using System.ComponentModel.DataAnnotations;

namespace HotelApplication.Models.Entities
{
    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? Description { get; set; }

        public List<BookingService> BookingServices { get; set; } = [];
    }
}
