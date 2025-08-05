using MamaBites_Api.Dtos.AboutPageAboutUsDtos;
using MamaBites_Api.Repositories.AboutPageAboutUsRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AboutPageAboutUsController : ControllerBase
    {
        private readonly IAboutPageAboutUsRepository _aboutPageAboutUsRepository;

        public AboutPageAboutUsController(IAboutPageAboutUsRepository aboutPageAboutUsRepoistory)
        {
            _aboutPageAboutUsRepository = aboutPageAboutUsRepoistory;
        }

        [HttpGet]
        public async Task<IActionResult> AbouPageAboutUsList()
        {
            var values = await _aboutPageAboutUsRepository.GetAllAboutPageAboutUs();
            return Ok(values);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateAboutPageAboutUs(UpdateAboutPageAboutUsDto updateAboutPageAboutUsDto)
        {
            await _aboutPageAboutUsRepository.UpdateAboutPageAboutUs(updateAboutPageAboutUsDto);
            return Ok("Hakkımızda Kısmı Başarıyla Güncellendi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAboutPageAboutUs(int id)
        {
            var value = await _aboutPageAboutUsRepository.GetAboutPageAboutUs(id);
            return Ok(value);
        }
    }
}
