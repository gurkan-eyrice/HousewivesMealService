using MamaBites_Api.Dtos.PMealDtos;
using MamaBites_Api.Dtos.TitleDtos;
using MamaBites_Api.Repositories.PMealRepository;
using MamaBites_Api.Repositories.TitleRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PMealController : ControllerBase
    {
        private readonly IPMealRepository _pMealRepository;

        public PMealController(IPMealRepository pMealRepository)
        {
            _pMealRepository = pMealRepository;
        }

        [HttpGet]
        public async Task<IActionResult> PMealList()
        {
            var values = await _pMealRepository.GetAllPMeal();
            return Ok(values);
        }

        [HttpPut]
        public async Task<IActionResult> UpdatePMeal(UpdatePMealDto updatePMealDto)
        {
            await _pMealRepository.UpdatePMeal(updatePMealDto);
            return Ok("Populer Yemek Kısmı Başarıyla Güncellendi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPMeal(int id)
        {
            var value = await _pMealRepository.GetPMeal(id);
            return Ok(value);
        }
    }
}
