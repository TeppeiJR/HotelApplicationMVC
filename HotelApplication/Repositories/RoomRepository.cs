using HotelApplication.Data;
using HotelApplication.Models.Entities;
using HotelApplication.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace HotelApplication.Repositories
{
    internal class RoomRepository : GenericRepository<Room, int>, IRoomRepository
    {
        public RoomRepository(HotelContext context) : base(context)
        {
        }

        public async Task<Room?> GetByNumberAsync(int roomNumber)
        {
            return await _context.Set<Room>()
                .FirstOrDefaultAsync(r => r.RoomNumber == roomNumber);
        }

        public async Task<IEnumerable<Room>> GetAvailableRoomsAsync(DateTime checkIn, DateTime checkOut, string? type = null)
        {
            var query = _context.Set<Room>().AsQueryable();

            query = query.Where(r => r.Status != RoomStatus.Maintenance);

            if (!string.IsNullOrEmpty(type) && Enum.TryParse<RoomType>(type, out var typeEnum))
            {
                query = query.Where(r => r.Type == typeEnum);
            }

            query = query.Where(r => !r.Bookings.Any(b =>
                !b.IsCancelled && 
                checkIn < b.CheckOutDate && checkOut > b.CheckInDate
            ));

            return await query.ToListAsync();
        }
    }
}
