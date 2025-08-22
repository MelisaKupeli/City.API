using City.API.Core;
using City.API.Core.Dtos.City;
using Microsoft.AspNetCore.Components.Forms.Mapping;
using City.API.Services;
using AutoMapper;

namespace City.API.Services.CityService
{
    public class CityService : ICityService
    {
        private static List<CityEntity> cityEntities = new List<CityEntity>
    {
        new CityEntity (),
        new CityEntity { Id = 1, Name="Trabzon"}
    };

        private readonly IMapper _mapper;
        public CityService(IMapper mapper)
        {
            _mapper = mapper;
        }
        public async Task<ServiceResponse<List<GetCity>>> AddCity(AddCity newcity)
        {
            var serviceResponse = new ServiceResponse<List<GetCity>>();
            CityEntity entity = _mapper.Map<CityEntity>(newcity);
            entity.Id = cityEntities.Max(x => x.Id) + 1;
            cityEntities.Add(entity);
            serviceResponse.Data = cityEntities.Select(x => _mapper.Map<GetCity>(x)).ToList();
            return await Task.FromResult(serviceResponse);
        }

      

        public async Task<object?> GetAllById(int id)
        {
            var serviceResponse = new ServiceResponse<GetCity>();
            var city = cityEntities.FirstOrDefault(x => x.Id == id);
            serviceResponse.Data = _mapper.Map<GetCity>(city);
            return await Task.FromResult(serviceResponse);
        }

        public async Task<ServiceResponse<List<GetCity>>> GetAllCity()
        {
            var serviceResponse = new ServiceResponse<List<GetCity>> { Data = cityEntities.Select(x => _mapper.Map<GetCity>(x)).ToList() };
            return await Task.FromResult(serviceResponse);
        }

        public async Task<ServiceResponse<GetCity>> GetAllCityById(int id)
        {
            var serviceResponse = new ServiceResponse<GetCity>();
            var city = cityEntities.FirstOrDefault(x => x.Id == id);
            serviceResponse.Data = _mapper.Map<GetCity>(city);
            return await Task.FromResult(serviceResponse);
        }

        public async Task<ServiceResponse<GetCity>> UpdateCity(UpdateCity updatedCity)
        {
            ServiceResponse<GetCity> serviceResponse = new ServiceResponse<GetCity>();
            try
            {
                CityEntity city = cityEntities.FirstOrDefault(x => x.Id == updatedCity.Id);
                city.Name = updatedCity.Name;
                city.Population = updatedCity.Population;
                city.Region = updatedCity.Region;

                serviceResponse.Data = _mapper.Map<GetCity>(city);
            }
            catch (Exception ex)
            {
                serviceResponse.Success = false;
                serviceResponse.Message = ex.Message;
            }

            return serviceResponse;
        }

        public async Task<ServiceResponse<List<GetCity>>> DeleteCity(int id)
        {
            ServiceResponse<List<GetCity>> serviceResponse = new ServiceResponse<List<GetCity>>();
            try
            {
                CityEntity city = cityEntities.First(x => x.Id == id);
                cityEntities.Remove(city);
                serviceResponse.Data = cityEntities.Select(x => _mapper.Map<GetCity>(x)).ToList();
            }
            catch (Exception ex)
            {
                serviceResponse.Success = false;
                serviceResponse.Message = ex.Message;
            }

            return serviceResponse;
        }
    }
}
