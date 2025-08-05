using MamaBites_Api.Dtos.LocationDtos;

namespace MamaBites_Api.Repositories.GetLocationRepository
{
    public interface IGetLocationRepository
    {
        Task<List<ResultCityDto>> GetAllCities();
        Task<List<ResultDistrictDto>> GetDistrictsByCityKeyAsync(int cityKey);
        Task<List<ResultNeighbourhoodDto>> GetNeighbourhoodsByDistrictKeyAsync(int districtKey);
    }
}
