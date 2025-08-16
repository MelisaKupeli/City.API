    using Microsoft.AspNetCore.Mvc;
    using City.API.Core;
    using City.API.Services.CityService;
using City.API.Core.Dtos.City;

namespace City.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CityController : ControllerBase
    {
    private readonly ICityService _cityService;
    public CityController(ICityService cityService)
        {
            _cityService = cityService;
        }



    [HttpGet]
    public async Task<ActionResult<ServiceResponse<List<GetCity>>>> Get()
        {
            return Ok(await _cityService.GetAllCity());
        }

    [HttpGet("{id}")]
    public async Task<ActionResult<ServiceResponse<GetCity>>> GetSingle(int id)
        {
            return Ok(await _cityService.GetAllCityById(id));
        }

    [HttpPost]
    public async Task<ActionResult<ServiceResponse<List<GetCity>>>> AddCity(AddCity newcity)
        {
            return Ok(await _cityService.AddCity(newcity));
        }
    }
    
}
