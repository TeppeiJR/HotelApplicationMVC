using HotelApplication.Models.Entities;

namespace HotelApplication.Repositories.Contracts
{
    public interface IRoomRepository : IGenericRepository<Room, int>
    {
        Task<Room?> GetByNumberAsync(int roomNumber);
        Task<IEnumerable<Room>> GetAvailableRoomsAsync(DateTime checkIn, DateTime checkOut, string? type = null);
    }
}
