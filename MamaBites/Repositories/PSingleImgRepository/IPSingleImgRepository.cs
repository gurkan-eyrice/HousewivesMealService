using MamaBites_Api.Dtos.PSingleImgDtos;

namespace MamaBites_Api.Repositories.PSingleImgRepository
{
    public interface IPSingleImgRepository
    {
        Task<List<ResultPSingleImgDto>> GetAllPSingleImg();
        Task CreatePSingleImg(CreatePSingleImgDto createPSingleImgDto);
        Task DeletePSingleImg(int id);
        Task UpdatePSingleImg(UpdatePSingleImgDto updatePSingleImgDto);
        Task<GetByIdPSingleImgDto> GetPSingleImg(int id);
        Task<List<ResultPSingleImgDto>> GetPSingleImgByUser(int id);
    }
}
