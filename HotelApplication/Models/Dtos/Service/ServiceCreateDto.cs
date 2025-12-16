namespace HotelApplication.Models.Dtos.Service
{
    public class ServiceCreateDto
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? Description { get; set; }
    }
}
