using MamaBites_Api.Dtos.ServiceDtos;

namespace MamaBites_Api.Repositories.ServiceRepository
{
    public interface IServiceRepository
    {
        Task<List<ResultServiceDto>> GetAllService();
        Task CreateService(CreateServiceDto createServiceDto);
        Task DeleteService(int id);
        Task UpdateService(UpdateServiceDto updateServiceDto);
        Task<GetByIDServiceDto> GetService(int id);
        Task ServiceStatusIsTrue(int id);
        Task ServiceStatusIsFalse(int id);
    }
}
