using MamaBites_Api.Dtos.AmenitiesSubDtos;

namespace MamaBites_Api.Repositories.AmenitiesSubRepository
{
    public interface IAmenitiesSubRepository
    {
        Task<List<ResultAmenitiesSubDto>> GetAllAmenitiesSub();
        Task CreateAmenitiesSub(CreateAmenitiesSubDto createAmenitiesSubDto);
        Task DeleteAmenitiesSub(int id);
        Task DeleteAmenitiesByMealIdAsync(int mealId);
        Task UpdateAmenitiesSub(UpdateAmenitiesSubDto updateAmenitiesSubDto);
        Task<GetByIdAmenitiesSubDto> GetAmenitiesSub(int id);
        Task<List<ResultAmenitiesSubDto>> GetAmenitiesSubWithMealId(int id);
    }
}
