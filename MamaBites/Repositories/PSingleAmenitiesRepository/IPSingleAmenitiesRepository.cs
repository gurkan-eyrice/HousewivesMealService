using MamaBites_Api.Dtos.PSingleAmenitiesDtos;

namespace MamaBites_Api.Repositories.PSingleAmenitiesRepository
{
    public interface IPSingleAmenitiesRepository
    {
        Task<List<ResultPSingleAmenitiesDto>> GetAllPSingleAmenities();
        Task CreatePSingleAmenities(CreatePSingleAmenitiesDto createPSingleAmenitiesDto);
        Task DeletePSingleAmenities(int id);
        Task UpdatePSingleAmenities(UpdatePSingleAmenitiesDto updatePSingleAmenitiesDto);
        Task<GetByIdPSingleAmenitiesDto> GetPSingleAmenities(int id);
        Task<List<ResultPSingleAmenitiesDto>> GetPSingleAmenitiesWithPS(int id);
    }
}
