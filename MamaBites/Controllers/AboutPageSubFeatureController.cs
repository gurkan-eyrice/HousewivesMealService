using MamaBites_Api.Repositories.AboutPageSubFeatureRepository;
using MamaBites_Api.Dtos.AboutPageSubFeatureDtos;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AboutPageSubFeatureController : ControllerBase
    {
        private readonly IAboutPageSubFeatureRepository _aboutPageSubFeatureRepository;

        public AboutPageSubFeatureController(IAboutPageSubFeatureRepository aboutPageSubFeatureRepository)
        {
            _aboutPageSubFeatureRepository = aboutPageSubFeatureRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAboutPageSubFeatureList()
        {
            var value = await _aboutPageSubFeatureRepository.GetAllAboutPageSubFeature();
            return Ok(value);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAboutPageSubFeature(CreateAboutPageSubFeatureDto createAboutPageSubFeatureDto)
        {
            await _aboutPageSubFeatureRepository.CreateAboutPageSubFeature(createAboutPageSubFeatureDto);
            return Ok("Alt Özellikler Kısmı Başarılı Bir Şekilde Eklendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAboutPageSubFeature(int id)
        {
            await _aboutPageSubFeatureRepository.DeleteAboutPageSubFeature(id);
            return Ok("Alt Özellikler Kısmı Başarılı Bir Şekilde Silindi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateAboutPageSubFeature(UpdateAboutPageSubFeatureDto updateAboutPageSubFeatureDto)
        {
            await _aboutPageSubFeatureRepository.UpdateAboutPageSubFeature(updateAboutPageSubFeatureDto);
            return Ok("Alt Özellikler Kısmı Başarıyla Güncellendi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAboutPageSubFeature(int id)
        {
            var value = await _aboutPageSubFeatureRepository.GetAboutPageSubFeature(id);
            return Ok(value);
        }

        [HttpGet("IsActiveIsTrue/{id}")]
        public async Task<IActionResult> IsActiveIsTrue(int id)
        {
            _aboutPageSubFeatureRepository.IsActiveIsTrue(id);
            return Ok("Alt Özellik, Artık Aktif");
        }

        [HttpGet("IsActiveIsFalse/{id}")]
        public async Task<IActionResult> IsActiveIsFalse(int id)
        {
            _aboutPageSubFeatureRepository.IsActiveIsFalse(id);
            return Ok("Alt Özellik, Artık Pasif");
        }
    }
}
