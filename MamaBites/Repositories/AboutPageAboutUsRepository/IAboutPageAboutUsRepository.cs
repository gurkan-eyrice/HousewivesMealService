using MamaBites_Api.Dtos.AboutPageAboutUsDtos;

namespace MamaBites_Api.Repositories.AboutPageAboutUsRepository
{
    public interface IAboutPageAboutUsRepository
    {
        Task<List<ResultAboutPageAboutUsDto>> GetAllAboutPageAboutUs();

        Task UpdateAboutPageAboutUs(UpdateAboutPageAboutUsDto updateAboutPageAboutUsDto);

        Task<GetByIdAboutPageAboutUsDto> GetAboutPageAboutUs(int id);
    }
}
