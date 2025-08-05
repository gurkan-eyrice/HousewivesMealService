using MamaBites_Api.Dtos.AboutPageWhyUsDtos;
using MamaBites_Api.Repositories.AboutPageWhyUsRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AboutPageWhyUsController : ControllerBase
    {
        private readonly IAboutPageWhyUsRepository _aboutPageWhyUsRepository;

        public AboutPageWhyUsController(IAboutPageWhyUsRepository aboutPageWhyUsRepository)
        {
            _aboutPageWhyUsRepository = aboutPageWhyUsRepository;
        }

        [HttpGet]
        public async Task<IActionResult> AbouPageWhyUsList()
        {
            var values = await _aboutPageWhyUsRepository.GetAllAboutPageWhyUs();
            return Ok(values);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateAboutPageWhyUs(UpdateAboutPageWhyUsDto updateAboutPageWhyUsDto)
        {
            await _aboutPageWhyUsRepository.UpdateAboutPageWhyUs(updateAboutPageWhyUsDto);
            return Ok("Neden Biz Kısmı Başarıyla Güncellendi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAboutPageWhyUs(int id)
        {
            var value = await _aboutPageWhyUsRepository.GetAboutPageWhyUs(id);
            return Ok(value);
        }
    }
}
