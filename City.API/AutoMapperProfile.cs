using AutoMapper;
using City.API.Core;
using City.API.Core.Dtos.City;

namespace City.API
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<CityEntity, GetCity>();
            CreateMap<AddCity, CityEntity>();
        }
    }
}