using AutoMapper;
using RoomEntity = HotelApplication.Models.Entities.Room;

namespace HotelApplication.Models.Dtos.Room
{
    public class RoomProfile : Profile
    {
        public RoomProfile()
        {
            CreateMap<RoomEntity, RoomDto>();

            CreateMap<RoomCreateDto, RoomEntity>().ReverseMap();
        }
    }
}
