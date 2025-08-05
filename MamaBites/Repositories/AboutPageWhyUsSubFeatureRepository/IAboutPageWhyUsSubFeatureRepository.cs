using MamaBites_Api.Dtos.AboutPageWhyUsSubFeatureDtos;

namespace MamaBites_Api.Repositories.AboutPageWhyUsSubFeatureRepository
{
    public interface IAboutPageWhyUsSubFeatureRepository
    {
        Task<List<ResultAboutPageWhyUsSubFeatureDto>> GetAllAboutPageWhyUsSubFeature();
        Task CreateAboutPageWhyUsSubFeature(CreateAboutPageWhyUsSubFeatureDto createAboutPageWhyUsSubFeatureDto);
        Task DeleteAboutPageWhyUsSubFeature(int id);
        Task UpdateAboutPageWhyUsSubFeature(UpdateAboutPageWhyUsSubFeatureDto updateAboutPageWhyUsSubFeatureDto);
        Task<GetByIdAboutPageWhyUsSubFeatureDto> GetAboutPageWhyUsSubFeature(int id);
        Task IsActiveIsTrue(int id);
        Task IsActiveIsFalse(int id);
    }
}
