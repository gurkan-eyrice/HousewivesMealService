using MamaBites_Api.Dtos.TitleDtos;
using MamaBites_Api.Repositories.TitleRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TitlesController : ControllerBase
    {
        private readonly ITitleRepository _titleRepository;

        public TitlesController(ITitleRepository titleRepository)
        {
            _titleRepository = titleRepository;
        }

        [HttpGet]
        public async Task<IActionResult> TitleList()
        {
            var values = await _titleRepository.GetAllTitle();
            return Ok(values);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateTitle(UpdateTitleDto updateTitleDto)
        {
            await _titleRepository.UpdateTitle(updateTitleDto);
            return Ok("Başlık Başarıyla Güncellendi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTitle(int id)
        {
            var value = await _titleRepository.GetTitle(id);
            return Ok(value);
        }
    }
}
