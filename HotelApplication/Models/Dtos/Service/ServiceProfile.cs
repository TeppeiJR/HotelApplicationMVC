using AutoMapper;
using ServiceEntity = HotelApplication.Models.Entities.Service;

namespace HotelApplication.Models.Dtos.Service
{
    public class ServiceProfile : Profile
    {
        public ServiceProfile()
        {
            CreateMap<ServiceEntity, ServiceDto>();
            CreateMap<ServiceCreateDto, ServiceEntity>().ReverseMap();
        }
    }
}
