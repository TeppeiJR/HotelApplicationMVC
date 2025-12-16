namespace HotelApplication.Models.Dtos.Room
{
    public class RoomDto
    {
        public int Id { get; set; }
        public int RoomNumber { get; set; }
        public string Type { get; set; } = string.Empty;
        public decimal PricePerNight { get; set; }
        public string Status { get; set; } = string.Empty;

        public int Capacity { get; set; }
        public string? Description { get; set; }
        public string? Image { get; set; }
        public bool HasWifi { get; set; }
        public bool HasAC { get; set; }
    }
}
