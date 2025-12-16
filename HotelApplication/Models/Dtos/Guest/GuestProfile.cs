using AutoMapper;
using GuestEntity = HotelApplication.Models.Entities.Guest;

namespace HotelApplication.Models.Dtos.Guest
{
    public class GuestProfile : Profile
    {
        public GuestProfile()
        {
            CreateMap<GuestEntity, GuestDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"));

            CreateMap<GuestCreateDto, GuestEntity>().ReverseMap();
        }
    }
}
