using MamaBites_Api.Dtos.MealDtos;

namespace MamaBites_Api.Repositories.MealRepository
{
    public interface IMealRepository
    {
        Task<List<ResultMealDto>> GetAllMeal();
        Task CreateMeal(CreateMealDto createMealDto);
        Task DeleteMeal(int id);
        Task UpdateMeal(UpdateMealDto updateMealDto);
        Task<GetByIdMealDto> GetMeal(int id);
        Task IsActiveIsTrue(int id);
        Task IsActiveIsFalse(int id);
        Task IsPopularIsTrue(int id);
        Task IsPopularIsFalse(int id);
        Task<List<ResultMealWithAmenitiesDto>> GetMealsWithAmenitiesAsync();
        Task<PagedResult<T>> GetPagedAsync<T>(string sql, int page, int pageSize, object parameters = null);
    }
}
