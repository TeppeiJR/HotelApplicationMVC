using HotelApplication.Models.Entities;

namespace HotelApplication.Models.Dtos.Room
{
    public class RoomCreateDto
    {
        public int RoomNumber { get; set; }
        public RoomType Type { get; set; }
        public decimal PricePerNight { get; set; }
        public RoomStatus Status { get; set; }
        public int Capacity { get; set; }
        public string? Description { get; set; }
        public IFormFile? ImageFile { get; set; }
        public bool HasWifi { get; set; }
        public bool HasAC { get; set; }
    }
}
