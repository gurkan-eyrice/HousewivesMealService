using MamaBites_Api.Dtos.AboutPageTotalNumbersDtos;
using MamaBites_Api.Repositories.AboutPageTotalNumbersRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AboutPageTotalNumbersController : ControllerBase
    {
        private readonly IAboutPageTotalNumbersRepository _aboutPageTotalNumbersRepository;

        public AboutPageTotalNumbersController(IAboutPageTotalNumbersRepository aboutPageTotalNumbersRepository)
        {
            _aboutPageTotalNumbersRepository = aboutPageTotalNumbersRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAboutPageTotalNumbersList()
        {
            var value = await _aboutPageTotalNumbersRepository.GetAllAboutPageTotalNumbers();
            return Ok(value);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAboutPageTotalNumbers(CreateAboutPageTotalNumbersDto createAboutPageTotalNumbersDto)
        {
            await _aboutPageTotalNumbersRepository.CreateAboutPageTotalNumbers(createAboutPageTotalNumbersDto);
            return Ok("Numara Kısmı Başarılı Bir Şekilde Eklendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAboutPageTotalNumbers(int id)
        {
            await _aboutPageTotalNumbersRepository.DeleteAboutPageTotalNumbers(id);
            return Ok("Numara Kısmı Başarılı Bir Şekilde Silindi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateAboutPageTotalNumbers(UpdateAboutPageTotalNumbersDto updateAboutPageTotalNumbersDto)
        {
            await _aboutPageTotalNumbersRepository.UpdateAboutPageTotalNumbers(updateAboutPageTotalNumbersDto);
            return Ok("Numara Kısmı Başarıyla Güncellendi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAboutPageTotalNumbers(int id)
        {
            var value = await _aboutPageTotalNumbersRepository.GetAboutPageTotalNumbers(id);
            return Ok(value);
        }

        [HttpGet("IsActiveIsTrue/{id}")]
        public async Task<IActionResult> IsActiveIsTrue(int id)
        {
            _aboutPageTotalNumbersRepository.IsActiveIsTrue(id);
            return Ok("Numara, Artık Aktif");
        }

        [HttpGet("IsActiveIsFalse/{id}")]
        public async Task<IActionResult> IsActiveIsFalse(int id)
        {
            _aboutPageTotalNumbersRepository.IsActiveIsFalse(id);
            return Ok("Numara, Artık Pasif");
        }
    }
}
