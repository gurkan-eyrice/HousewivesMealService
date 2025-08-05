using MamaBites_Api.Dtos.PSalerDtos;

namespace MamaBites_Api.Repositories.PSalerRepository
{
    public interface IPSalerRepository
    {
        Task<List<ResultPSalerDto>> GetAllPSaler();

        Task UpdatePSaler(UpdatePSalerDto pSalerDto);

        Task<GetByIdPSalerDto> GetPSaler(int id);
    }
}
