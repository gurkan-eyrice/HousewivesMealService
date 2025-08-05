using MamaBites_Api.Dtos.AboutPageTotalNumbersDtos;

namespace MamaBites_Api.Repositories.AboutPageTotalNumbersRepository
{
    public interface IAboutPageTotalNumbersRepository
    {
        Task<List<ResultAboutPageTotalNumbersDto>> GetAllAboutPageTotalNumbers();
        Task CreateAboutPageTotalNumbers(CreateAboutPageTotalNumbersDto createAboutPageTotalNumbersDto);
        Task DeleteAboutPageTotalNumbers(int id);
        Task UpdateAboutPageTotalNumbers(UpdateAboutPageTotalNumbersDto updateAboutPageTotalNumbersDto);
        Task<GetByIdAboutPageTotalNumbersDto> GetAboutPageTotalNumbers(int id);
        Task IsActiveIsTrue(int id);
        Task IsActiveIsFalse(int id);
    }
}
