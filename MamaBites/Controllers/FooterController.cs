using MamaBites_Api.Dtos.FooterDtos;
using MamaBites_Api.Repositories.FooterRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FooterController : ControllerBase
    {
        private readonly IFooterRepository _footerRepository;

        public FooterController(IFooterRepository footerRepository)
        {
            _footerRepository = footerRepository;
        }

        [HttpGet]
        public async Task<IActionResult> FooterList()
        {
            var values = await _footerRepository.GetAllFooter();
            return Ok(values);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateFooter(UpdateFooterDto updateFooterDto)
        {
            await _footerRepository.UpdateFooter(updateFooterDto);
            return Ok("Footer Başarıyla Güncellendi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetFooter(int id)
        {
            var value = await _footerRepository.GetFooter(id);
            return Ok(value);
        }
    }
}
