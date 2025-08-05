using MamaBites_Api.Dtos.AmenitiesSubDtos;
using MamaBites_Api.Repositories.AmenitiesSubRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AmenitiesSubController : ControllerBase
    {
        private readonly IAmenitiesSubRepository _amenitiesSubRepository;

        public AmenitiesSubController(IAmenitiesSubRepository amenitiesSubRepository)
        {
            _amenitiesSubRepository = amenitiesSubRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAmenitiesSubList()
        {
            var value = await _amenitiesSubRepository.GetAllAmenitiesSub();
            return Ok(value);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAmenitiesSub(CreateAmenitiesSubDto createAmenitiesSubDto)
        {
            await _amenitiesSubRepository.CreateAmenitiesSub(createAmenitiesSubDto);
            return Ok("AmenitiesSub Kısmı Başarılı Bir Şekilde Eklendi");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAmenitiesSub(int id)
        {
            await _amenitiesSubRepository.DeleteAmenitiesSub(id);
            return Ok("AmenitiesSub Kısmı Başarılı Bir Şekilde Silindi");
        }
        [HttpDelete("DeleteAmenitiesByMealIdAsync/{id}")]
        public async Task<IActionResult> DeleteAmenitiesByMealIdAsync(int id)
        {
            await _amenitiesSubRepository.DeleteAmenitiesByMealIdAsync(id);
            return Ok("AmenitiesSublar Başarılı Bir Şekilde Silindi");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateAmenitiesSub(UpdateAmenitiesSubDto updateAmenitiesSubDto)
        {
            await _amenitiesSubRepository.UpdateAmenitiesSub(updateAmenitiesSubDto);
            return Ok("AmenitiesSub Kısmı Başarıyla Güncellendi");
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAmenitiesSub(int id)
        {
            var value = await _amenitiesSubRepository.GetAmenitiesSub(id);
            return Ok(value);
        }
        [HttpGet("GetAmenitiesSubWithMealId")]
        public async Task<IActionResult> GetAmenitiesSubWithMealId(int id)
        {
            var values = await _amenitiesSubRepository.GetAmenitiesSubWithMealId(id);
            return Ok(values);
        }
    }
}
