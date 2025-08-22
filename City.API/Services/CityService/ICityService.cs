using City.API.Core;
using City.API.Core.Dtos.City;

namespace City.API.Services.CityService
{
    public interface ICityService
    {
        Task<ServiceResponse<List<GetCity>>> GetAllCity();
        Task<ServiceResponse<GetCity>> GetAllCityById(int id);
        Task<ServiceResponse<List<GetCity>>> AddCity(AddCity newcity);
        Task<object?> GetAllById(int id);
        Task<ServiceResponse<GetCity>> UpdateCity(UpdateCity updatedcity);
        Task<ServiceResponse<List<GetCity>>> DeleteCity(int id);
    }

}
