using HotelApplication.Models.Entities;

namespace HotelApplication.Repositories.Contracts
{
    public interface IBookingRepository : IGenericRepository<Booking, int>
    {
        Task<IEnumerable<Booking>> GetBookingsWithDetailsAsync(string? searchTerm = null);
        Task<Booking?> GetBookingWithDetailsAsync(int id);
        Task<IEnumerable<Booking>> GetBookingsByEmailAsync(string email);
    }
}
