using MamaBites_Api.Repositories.GetLocationRepository;
using MamaBites_Api.Repositories.LogoRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GetLocationController : ControllerBase
    {
        private readonly IGetLocationRepository _getLocationRepository;

        public GetLocationController(IGetLocationRepository getLocationRepository)
        {
            _getLocationRepository = getLocationRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetCityList()
        {
            var value = await _getLocationRepository.GetAllCities();
            return Ok(value);
        }

        [HttpGet("turkey-districts")]
        public async Task<IActionResult> GetDistrictsByCityKey([FromQuery] int cityKey)
        {
            var value = await _getLocationRepository.GetDistrictsByCityKeyAsync(cityKey);
            return Ok(value);
        }

        [HttpGet("turkey-neighbourhoods")]
        public async Task<IActionResult> GetNeighbourhoodsByDistrictKey([FromQuery] int districtKey)
        {
            var value = await _getLocationRepository.GetNeighbourhoodsByDistrictKeyAsync(districtKey);
            return Ok(value);
        }
    }
}
