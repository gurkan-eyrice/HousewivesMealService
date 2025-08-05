using MamaBites_Api.Dtos.AboutPageWhyUsDtos;

namespace MamaBites_Api.Repositories.AboutPageWhyUsRepository
{
    public interface IAboutPageWhyUsRepository
    {
        Task<List<ResultAboutPageWhyUsDto>> GetAllAboutPageWhyUs();

        Task UpdateAboutPageWhyUs(UpdateAboutPageWhyUsDto updateAboutPageWhyUsDto);

        Task<GetByIdAboutPageWhyUsDto> GetAboutPageWhyUs(int id);
    }
}
