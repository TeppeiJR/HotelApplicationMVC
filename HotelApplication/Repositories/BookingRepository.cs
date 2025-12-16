using HotelApplication.Data;
using HotelApplication.Models.Entities;
using HotelApplication.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace HotelApplication.Repositories
{
    internal class BookingRepository : GenericRepository<Booking, int>, IBookingRepository
    {
        public BookingRepository(HotelContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Booking>> GetBookingsWithDetailsAsync(string? searchTerm = null)
        {
            IQueryable<Booking> query = _context.Set<Booking>()
                .Include(b => b.Guest)
                .Include(b => b.Room)
                .OrderByDescending(b => b.CheckInDate);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(b =>
                    b.Guest.Email.Contains(searchTerm) ||
                    b.Guest.LastName.Contains(searchTerm));
            }

            return await query.ToListAsync();
        }

        public async Task<Booking?> GetBookingWithDetailsAsync(int id)
        {
            return await _context.Set<Booking>()
                .Include(b => b.Guest)
                .Include(b => b.Room)
                .Include(b => b.BookingServices)
                    .ThenInclude(bs => bs.Service)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<IEnumerable<Booking>> GetBookingsByEmailAsync(string email)
        {
            return await _context.Set<Booking>()
                .Include(b => b.Room) 
                .Include(b => b.Guest)
                .Where(b => b.Guest.Email == email)
                .OrderByDescending(b => b.CheckInDate)
                .ToListAsync();
        }
    }
}
