using AutoMapper;
using BookingEntity = HotelApplication.Models.Entities.Booking;

namespace HotelApplication.Models.Dtos.Booking
{
    public class BookingProfile : Profile
    {
        public BookingProfile()
        {
            CreateMap<BookingEntity, BookingDto>()
                .ForMember(dest => dest.TotalNights, opt => opt.MapFrom(src => (src.CheckOutDate - src.CheckInDate).Days))
                .ForMember(dest => dest.GuestName, opt => opt.MapFrom(src => $"{src.Guest.FirstName} {src.Guest.LastName}"))
                .ForMember(dest => dest.GuestEmail, opt => opt.MapFrom(src => src.Guest.Email))
                .ForMember(dest => dest.RoomInfo, opt => opt.MapFrom(src => $"#{src.Room.RoomNumber} ({src.Room.Type})"))

                .ForMember(dest => dest.GuestPhone, opt => opt.MapFrom(src => src.Guest.Phone))
                .ForMember(dest => dest.RoomPricePerNight, opt => opt.MapFrom(src => src.Room.PricePerNight))

                .ForMember(dest => dest.Services, opt => opt.MapFrom(src =>
                    src.BookingServices.Select(bs => new ServiceItemDto
                    {
                        Name = bs.Service.Name,
                        Price = bs.Service.Price 
                    })));

            CreateMap<BookingCreateDto, BookingEntity>()
                .ForMember(dest => dest.BookingServices, opt => opt.Ignore());
        }
    }
}
