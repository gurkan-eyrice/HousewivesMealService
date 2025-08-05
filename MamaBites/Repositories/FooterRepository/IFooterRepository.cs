using MamaBites_Api.Dtos.FooterDtos;

namespace MamaBites_Api.Repositories.FooterRepository
{
    public interface IFooterRepository
    {
        Task<List<ResultFooterDto>> GetAllFooter();
        Task UpdateFooter(UpdateFooterDto updateFooterDto);
        Task<GetByIdFooterDto> GetFooter(int id);
    }
}
