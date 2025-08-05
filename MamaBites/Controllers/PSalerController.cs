using MamaBites_Api.Dtos.PSalerDtos;
using MamaBites_Api.Repositories.PSalerRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PSalerController : ControllerBase
    {
        private readonly IPSalerRepository _pSalerRepository;

        public PSalerController(IPSalerRepository pSalerRepository)
        {
            _pSalerRepository = pSalerRepository;
        }

        [HttpGet]
        public async Task<IActionResult> PSalerList()
        {
            var values = await _pSalerRepository.GetAllPSaler();
            return Ok(values);
        }

        [HttpPut]
        public async Task<IActionResult> UpdatePSaler(UpdatePSalerDto updatePSalerDto)
        {
            await _pSalerRepository.UpdatePSaler(updatePSalerDto);
            return Ok("Populer Satıcı Kısmı Başarıyla Güncellendi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPSaler(int id)
        {
            var value = await _pSalerRepository.GetPSaler(id);
            return Ok(value);
        }
    }
}
