using HotelApplication.Data;
using HotelApplication.Models.Entities;
using HotelApplication.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace HotelApplication.Repositories
{
    internal class GuestRepository : GenericRepository<Guest, int>, IGuestRepository
    {
        public GuestRepository(HotelContext context) : base(context)
        {
        }

        public async Task<Guest?> FindByEmailAsync(string email)
        {
            return await _context.Set<Guest>()
                .FirstOrDefaultAsync(g => g.Email == email);
        }

        public async Task<bool> HasActiveBookingsAsync(int guestId)
        {
            return await _context.Set<Booking>()
                .AnyAsync(b => b.GuestId == guestId
                               && b.CheckOutDate >= DateTime.Today
                               && !b.IsCancelled);
        }

        public async Task<IEnumerable<Guest>> SearchByMailPartAsync(string emailPart)
        {
            return await _context.Set<Guest>()
                .Where(g => g.Email.Contains(emailPart)) 
                .ToListAsync();
        }
    }
}
