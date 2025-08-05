using MamaBites_Api.Dtos.WhoWeAreDtos;

namespace MamaBites_Api.Repositories.WhoWeAreRepository
{
    public interface IWhoWeAreRepository
    {
        Task<List<ResultWhoWeAreDto>> GetAllWhoWeAre();
        Task UpdateWhoWeAre(UpdateWhoWeAreDto updateWhoWeAreDto);
        Task<GetByIdWhoWeAreDto> GetWhoWeAre(int id);
    }
}
