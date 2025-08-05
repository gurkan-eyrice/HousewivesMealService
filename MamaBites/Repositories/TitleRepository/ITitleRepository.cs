using MamaBites_Api.Dtos.TitleDtos;

namespace MamaBites_Api.Repositories.TitleRepository
{
    public interface ITitleRepository
    {
        Task<List<ResultTitleDto>> GetAllTitle();

        Task UpdateTitle(UpdateTitleDto titleDto);

        Task<GetByIdTitleDto> GetTitle(int id);
    }
}
