using MamaBites_Api.Dtos.PSingleDtos;
using MamaBites_Api.Repositories.PSingleRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PropertySingleController : ControllerBase
    {
        private readonly IPSingleRepository _pSingleRepository;

        public PropertySingleController(IPSingleRepository pSingleRepository)
        {
            _pSingleRepository = pSingleRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetPSingleList()
        {
            var value = await _pSingleRepository.GetAllPSingle();
            return Ok(value);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePSingle(CreatePSingleDto createPSingleDto)
        {
            int newId = await _pSingleRepository.CreatePSingle(createPSingleDto);
            return Ok(new { message = "PSingle Kısmı Başarılı Bir Şekilde Eklendi", id = newId });
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePSingle(int id)
        {
            int deletedId = await _pSingleRepository.DeletePSingle(id);
            if (deletedId == 0)
            {
                return NotFound("PSingle bulunamadı.");
            }

            return Ok(new { message = "PSingle Kısmı Başarılı Bir Şekilde Silindi", id = deletedId });
        }
        [HttpPut]
        public async Task<IActionResult> UpdatePSingle(UpdatePSingleDto updatePSingleDto)
        {
            await _pSingleRepository.UpdatePSingle(updatePSingleDto);
            return Ok("PSingle Kısmı Başarıyla Güncellendi");
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPSingle(int id)
        {
            var value = await _pSingleRepository.GetPSingle(id);
            return Ok(value);
        }

        [HttpGet("GetPSingleWithEmail/{id}")]
        public async Task<IActionResult> GetPSingleWithEmail(int id)
        {
            var value = await _pSingleRepository.GetPSingleWithEmail(id);
            return Ok(value);
        }

        [HttpGet("GetPSingleWithUserCity/{id}")]
        public async Task<IActionResult> GetPSingleWithUserCity(int id)
        {
            var value = await _pSingleRepository.GetPSingleWithUserCity(id);
            return Ok(value);
        }

        [HttpGet("IsActiveIsTrue/{id}")]
        public async Task<IActionResult> IsActiveIsTrue(int id)
        {
            _pSingleRepository.IsActiveIsTrue(id);
            return Ok("PSingle, Artık Aktif");
        }

        [HttpGet("IsActiveIsFalse/{id}")]
        public async Task<IActionResult> IsActiveIsFalse(int id)
        {
            _pSingleRepository.IsActiveIsFalse(id);
            return Ok("PSingle, Artık Pasif");
        }

        [HttpGet("GetPSingleByUser")]
        public async Task<IActionResult> GetPSingleByUser(int id)
        {
            var values = await _pSingleRepository.GetPSingleByUserAsync(id);
            return Ok(values);
        }

        [HttpGet("GetPSingleWithImagesAsync")]
        public async Task<IActionResult> GetPSingleWithImagesAsync(int id)
        {
            var values = await _pSingleRepository.GetPSingleWithImagesAsync(id);
            return Ok(values);
        }

        [HttpGet("GetPSingleByMealAsync")]
        public async Task<IActionResult> GetPSingleByMealAsync(int id)
        {
            var values = await _pSingleRepository.GetPSingleByMealAsync(id);
            return Ok(values);
        }

        [HttpGet("GetPSingleByUserCityAsync")]
        public async Task<IActionResult> GetPSingleByUserCityAsync(int id)
        {
            var values = await _pSingleRepository.GetPSingleByUserCityAsync(id);
            return Ok(values);
        }
    }
}
