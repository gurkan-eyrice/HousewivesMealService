using MamaBites_Api.Dtos.MealDtos;
using MamaBites_Api.Repositories.MealRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MealsController : ControllerBase
    {
        private readonly IMealRepository _mealRepository;

        public MealsController(IMealRepository mealRepository)
        {
            _mealRepository = mealRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetMealList()
        {
            var value = await _mealRepository.GetAllMeal();
            return Ok(value);
        }

        [HttpGet("IsActiveIsTrue/{id}")]
        public async Task<IActionResult> IsActiveIsTrue(int id)
        {
            _mealRepository.IsActiveIsTrue(id);
            return Ok("Yemek, Artık Aktif");
        }

        [HttpGet("IsActiveIsFalse/{id}")]
        public async Task<IActionResult> IsActiveIsFalse(int id)
        {
            _mealRepository.IsActiveIsFalse(id);
            return Ok("Yemek, Artık Pasif");
        }

        [HttpGet("IsPopularIsTrue/{id}")]
        public async Task<IActionResult> IsPopularIsTrue(int id)
        {
            _mealRepository.IsPopularIsTrue(id);
            return Ok("Yemek, Popüler Yemekler Arasına Eklendi");
        }

        [HttpGet("IsPopularIsFalse/{id}")]
        public async Task<IActionResult> IsPopularIsFalse(int id)
        {
            _mealRepository.IsPopularIsFalse(id);
            return Ok("Yemek, Popüler Yemekler Arasından Çıkarıldı");
        }

        [HttpPost]
        public async Task<IActionResult> CreateMeal(CreateMealDto createMealDto)
        {
            await _mealRepository.CreateMeal(createMealDto);
            return Ok("Yemek Kısmı Başarılı Bir Şekilde Eklendi");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMeal(int id)
        {
            await _mealRepository.DeleteMeal(id);
            return Ok("Meal Kısmı Başarılı Bir Şekilde Silindi");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateMeal(UpdateMealDto updateMealDto)
        {
            await _mealRepository.UpdateMeal(updateMealDto);
            return Ok("Meal Kısmı Başarıyla Güncellendi");
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMeal(int id)
        {
            var value = await _mealRepository.GetMeal(id);
            return Ok(value);
        }

        [HttpGet("GetMealsWithAmenitiesAsync")]
        public async Task<IActionResult> GetMealsWithAmenitiesAsync()
        {
            var value = await _mealRepository.GetMealsWithAmenitiesAsync();
            return Ok(value);
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetPagedListings(int page = 1, int pageSize = 15)
        {
            string sql = "SELECT * FROM Meal"; // Ürünleri listeleyen SQL sorgusu

            var pagedResult = await _mealRepository.GetPagedAsync<ResultMealDto>(sql, page, pageSize);

            return Ok(pagedResult);
        }
    }
}
