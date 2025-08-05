using MamaBites_Api.Dtos.AboutPageSubFeatureDtos;

namespace MamaBites_Api.Repositories.AboutPageSubFeatureRepository
{
    public interface IAboutPageSubFeatureRepository
    {
        Task<List<ResultAboutPageSubFeatureDto>> GetAllAboutPageSubFeature();
        Task CreateAboutPageSubFeature(CreateAboutPageSubFeatureDto createAboutPageSubFeatureDto);
        Task DeleteAboutPageSubFeature(int id);
        Task UpdateAboutPageSubFeature(UpdateAboutPageSubFeatureDto updateAboutPageSubFeatureDto);
        Task<GetByIdAboutPageSubFeatureDto> GetAboutPageSubFeature(int id);
        Task IsActiveIsTrue(int id);
        Task IsActiveIsFalse(int id);
    }
}
