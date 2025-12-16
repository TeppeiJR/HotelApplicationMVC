using HotelApplication.Repositories.Contracts;

namespace HotelApplication.Repositories
{
    public static class RepositoryServiceCollectionExtensions
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
            
            services.AddScoped<IRoomRepository, RoomRepository>();

            services.AddScoped<IGuestRepository, GuestRepository>();

            services.AddScoped<IBookingRepository, BookingRepository>();

            services.AddScoped<IServiceRepository, ServiceRepository>();

            return services;
        }
    }
}
