using MamaBites_Api.Dtos.PSingleDtos;

namespace MamaBites_Api.Repositories.PSingleRepository
{
    public interface IPSingleRepository
    {
        Task<List<ResultPSingleDto>> GetAllPSingle();
        Task<List<ResultPSingleWithMealUserByUserDto>> GetPSingleByUserAsync(int id);
        Task<List<ResultPSingleWithImagesDto>> GetPSingleByMealAsync(int id);
        Task<int> CreatePSingle(CreatePSingleDto createPSingleDto);
        Task<int> DeletePSingle(int id);
        Task UpdatePSingle(UpdatePSingleDto updatePSingleDto);
        Task<GetByIdPSingleDto> GetPSingle(int id);
        Task IsActiveIsTrue(int id);
        Task IsActiveIsFalse(int id);
        Task<List<ResultPSingleWithImagesDto>> GetPSingleWithImagesAsync(int id);
        Task<List<ResultPSingleWithUserCityDto>> GetPSingleByUserCityAsync(int id);
        Task<GetByIdPSingleWithUserEmailDto> GetPSingleWithEmail(int id);
        Task<GetByIdPSingleWithUserCityDto> GetPSingleWithUserCity(int id);
    }
}
