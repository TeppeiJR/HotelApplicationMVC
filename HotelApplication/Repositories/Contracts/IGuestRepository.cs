using HotelApplication.Models.Entities;

namespace HotelApplication.Repositories.Contracts
{
    public interface IGuestRepository : IGenericRepository<Guest, int>
    {
        Task<Guest?> FindByEmailAsync(string email);
        Task<bool> HasActiveBookingsAsync(int guestId);
        Task<IEnumerable<Guest>> SearchByMailPartAsync(string emailPart);
    }
}
