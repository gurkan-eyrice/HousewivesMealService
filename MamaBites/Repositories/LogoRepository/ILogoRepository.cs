using MamaBites_Api.Dtos.LogoDtos;

namespace MamaBites_Api.Repositories.LogoRepository
{
    public interface ILogoRepository
    {
        Task<List<ResultLogoDto>> GetAllLogo();
        Task CreateLogo(CreateLogoDto createLogoDto);
        Task DeleteLogo(int id);
        Task UpdateLogo(UpdateLogoDto updateLogoDto);
        Task<GetByIdLogoDto> GetLogo(int id);
        Task IsActiveIsTrue(int id);
        Task IsActiveIsFalse(int id);
    }
}
