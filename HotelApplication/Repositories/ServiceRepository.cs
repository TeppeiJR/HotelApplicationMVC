using HotelApplication.Data;
using HotelApplication.Models.Entities;
using HotelApplication.Repositories.Contracts;

namespace HotelApplication.Repositories
{
    internal class ServiceRepository : GenericRepository<Service, int>, IServiceRepository
    {
        public ServiceRepository(HotelContext context) : base(context)
        {
        }
    }
}
