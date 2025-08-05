using MamaBites_Api.Dtos.AboutPageWhyUsSubFeatureDtos;
using MamaBites_Api.Repositories.AboutPageWhyUsSubFeatureRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AboutPageWhyUsSubFeatureController : ControllerBase
    {
        private readonly IAboutPageWhyUsSubFeatureRepository _aboutPageWhyUsSubFeatureRepository;

        public AboutPageWhyUsSubFeatureController(IAboutPageWhyUsSubFeatureRepository aboutPageWhyUsSubFeatureRepository)
        {
            _aboutPageWhyUsSubFeatureRepository = aboutPageWhyUsSubFeatureRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAboutPageWhyUsSubFeatureList()
        {
            var value = await _aboutPageWhyUsSubFeatureRepository.GetAllAboutPageWhyUsSubFeature();
            return Ok(value);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAboutPageWhyUsSubFeature(CreateAboutPageWhyUsSubFeatureDto createAboutPageWhyUsSubFeatureDto)
        {
            await _aboutPageWhyUsSubFeatureRepository.CreateAboutPageWhyUsSubFeature(createAboutPageWhyUsSubFeatureDto);
            return Ok("Neden Biz Alt Özellikler Kısmı Başarılı Bir Şekilde Eklendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAboutPageWhyUsSubFeature(int id)
        {
            await _aboutPageWhyUsSubFeatureRepository.DeleteAboutPageWhyUsSubFeature(id);
            return Ok("Neden Biz Alt Özellikler Kısmı Başarılı Bir Şekilde Silindi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateAboutPageWhyUsSubFeature(UpdateAboutPageWhyUsSubFeatureDto updateAboutPageWhyUsSubFeatureDto)
        {
            await _aboutPageWhyUsSubFeatureRepository.UpdateAboutPageWhyUsSubFeature(updateAboutPageWhyUsSubFeatureDto);
            return Ok("Neden Biz Alt Özellikler Kısmı Başarıyla Güncellendi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAboutPageWhyUsSubFeature(int id)
        {
            var value = await _aboutPageWhyUsSubFeatureRepository.GetAboutPageWhyUsSubFeature(id);
            return Ok(value);
        }

        [HttpGet("IsActiveIsTrue/{id}")]
        public async Task<IActionResult> IsActiveIsTrue(int id)
        {
            _aboutPageWhyUsSubFeatureRepository.IsActiveIsTrue(id);
            return Ok("Neden Biz Alt Özellik, Artık Aktif");
        }

        [HttpGet("IsActiveIsFalse/{id}")]
        public async Task<IActionResult> IsActiveIsFalse(int id)
        {
            _aboutPageWhyUsSubFeatureRepository.IsActiveIsFalse(id);
            return Ok("Neden Biz Alt Özellik, Artık Pasif");
        }
    }
}
