using MamaBites_Api.Dtos.PSingleAmenitiesDtos;
using MamaBites_Api.Repositories.PSingleAmenitiesRepository;
using MamaBites_Api.Repositories.PSingleAmenitiesRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PSingleAmenitiesController : ControllerBase
    {
        private readonly IPSingleAmenitiesRepository _pSingleAmenitiesRepository;

        public PSingleAmenitiesController(IPSingleAmenitiesRepository pSingleAmenitiesRepository)
        {
            _pSingleAmenitiesRepository = pSingleAmenitiesRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetPSingleAmenitiesList()
        {
            var value = await _pSingleAmenitiesRepository.GetAllPSingleAmenities();
            return Ok(value);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePSingleAmenities(CreatePSingleAmenitiesDto createPSingleAmenitiesDto)
        {
            await _pSingleAmenitiesRepository.CreatePSingleAmenities(createPSingleAmenitiesDto);
            return Ok("Malzemeler Kısmı Başarılı Bir Şekilde Eklendi");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePSingleAmenities(int id)
        {
            await _pSingleAmenitiesRepository.DeletePSingleAmenities(id);
            return Ok("Malzemeler Kısmı Başarılı Bir Şekilde Silindi");
        }
        [HttpPut]
        public async Task<IActionResult> UpdatePSingleAmenities(UpdatePSingleAmenitiesDto updatePSingleAmenitiesDto)
        {
            await _pSingleAmenitiesRepository.UpdatePSingleAmenities(updatePSingleAmenitiesDto);
            return Ok("Malzemeler Kısmı Başarıyla Güncellendi");
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPSingleAmenities(int id)
        {
            var value = await _pSingleAmenitiesRepository.GetPSingleAmenities(id);
            return Ok(value);
        }

        [HttpGet("GetPSingleAmenitiesWithPS")]
        public async Task<IActionResult> GetPSingleAmenitiesWithPS(int id)
        {
            var values = await _pSingleAmenitiesRepository.GetPSingleAmenitiesWithPS(id);
            return Ok(values);
        }
    }
}
