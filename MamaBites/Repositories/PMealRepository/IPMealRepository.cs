using MamaBites_Api.Dtos.PMealDtos;
using MamaBites_Api.Dtos.TitleDtos;

namespace MamaBites_Api.Repositories.PMealRepository
{
    public interface IPMealRepository
    {
        Task<List<ResultPMealDto>> GetAllPMeal();

        Task UpdatePMeal(UpdatePMealDto pMealDto);

        Task<GetByIdPMealDto> GetPMeal(int id);
    }
}
