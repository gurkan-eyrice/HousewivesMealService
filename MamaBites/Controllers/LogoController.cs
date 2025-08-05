using MamaBites_Api.Dtos.LogoDtos;
using MamaBites_Api.Repositories.LogoRepository;
using MamaBites_Api.Repositories.LogoRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogoController : ControllerBase
    {
        private readonly ILogoRepository _logoRepository;

        public LogoController(ILogoRepository logoRepository)
        {
            _logoRepository = logoRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetLogoList()
        {
            var value = await _logoRepository.GetAllLogo();
            return Ok(value);
        }

        [HttpPost]
        public async Task<IActionResult> CreateLogo(CreateLogoDto createLogoDto)
        {
            await _logoRepository.CreateLogo(createLogoDto);
            return Ok("Logo Kısmı Başarılı Bir Şekilde Eklendi");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLogo(int id)
        {
            await _logoRepository.DeleteLogo(id);
            return Ok("Logo Kısmı Başarılı Bir Şekilde Silindi");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateLogo(UpdateLogoDto updateLogoDto)
        {
            await _logoRepository.UpdateLogo(updateLogoDto);
            return Ok("Logo Kısmı Başarıyla Güncellendi");
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetLogo(int id)
        {
            var value = await _logoRepository.GetLogo(id);
            return Ok(value);
        }

        [HttpGet("IsActiveIsTrue/{id}")]
        public async Task<IActionResult> IsActiveIsTrue(int id)
        {
            _logoRepository.IsActiveIsTrue(id);
            return Ok("Logo, Artık Aktif");
        }

        [HttpGet("IsActiveIsFalse/{id}")]
        public async Task<IActionResult> IsActiveIsFalse(int id)
        {
            _logoRepository.IsActiveIsFalse(id);
            return Ok("Logo, Artık Pasif");
        }
    }
}
