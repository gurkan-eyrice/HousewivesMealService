using MamaBites_UI.Dtos.AmenitiesSubDtos;
using MamaBites_UI.Dtos.MealDtos;
using MamaBites_UI.Dtos.PSingleDtos;
using MamaBites_UI.Filters;
using MamaBites_UI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Text;

namespace MamaBites_UI.Controllers
{
    [RestrictBranchAccess]
    public class FilterController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;

        public FilterController(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
        }
        public async Task<IActionResult> Index(int id, int page = 1)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Meals/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var value = JsonConvert.DeserializeObject<GetByIdMealDto>(jsonData);
                ViewData["CurrentPage"] = page;
                return View(value);
            }

            return View();
        }

        [Route("Filter/[action]")]
        [HttpPost]
        public async Task<IActionResult> ApplyFilter([FromForm] FilterDataDto filterData, int id, string city, int? minPrice = null, int? maxPrice = null)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}PropertySingle/GetPSingleByUserCityAsync?id={id}");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var value = JsonConvert.DeserializeObject<List<ResultPSingleWithUserCityDto>>(jsonData);

                // Virgülle ayrılmış string'leri diziye dönüştürüyoruz
                var addedIngredients = string.IsNullOrEmpty(filterData.AddedIngredients?.FirstOrDefault())
                    ? new string[0]
                    : filterData.AddedIngredients.FirstOrDefault().Split(',');

                var removedIngredients = string.IsNullOrEmpty(filterData.RemovedIngredients?.FirstOrDefault())
                    ? new string[0]
                    : filterData.RemovedIngredients.FirstOrDefault().Split(',');

                // Filtreleme işlemi
                var filteredResults = value;

                // Eğer eklenen malzemeler varsa, bunlara sahip olanları al
                if (addedIngredients.Length > 0)
                {
                    filteredResults = filteredResults
                        .Where(item => item.Amenities != null &&
                                       item.Amenities.Any(amenity =>
                                           addedIngredients.Contains(amenity.AmenitiesName, StringComparer.OrdinalIgnoreCase)))
                        .ToList();
                }

                // Eğer çıkarılan malzemeler varsa, bunlara sahip olmayanları al
                if (removedIngredients.Length > 0)
                {
                    filteredResults = filteredResults
                        .Where(item => item.Amenities == null || // Eğer amenity yoksa zaten filtrelemeye gerek yok
                                       !item.Amenities.Any(amenity =>
                                           removedIngredients.Contains(amenity.AmenitiesName, StringComparer.OrdinalIgnoreCase)))
                        .ToList();
                }

                if (minPrice.HasValue)
                {
                    filteredResults = filteredResults
                        .Where(item => item.Price >= minPrice.Value)
                        .ToList();
                }

                if (maxPrice.HasValue)
                {
                    filteredResults = filteredResults
                        .Where(item => item.Price <= maxPrice.Value)
                        .ToList();
                }

                if (!string.IsNullOrWhiteSpace(city))
                {
                    filteredResults = filteredResults
                        .Where(item => !string.IsNullOrEmpty(item.City) &&
                                       item.City.IndexOf(city, StringComparison.OrdinalIgnoreCase) >= 0)
                        .ToList();
                }

                // Filtrelenmiş sonuçları dönüyoruz
                HttpContext.Session.SetString("FilteredResults", JsonConvert.SerializeObject(filteredResults));

                // Yönlendirme veya başka bir işlem yapabilirsiniz
                return RedirectToAction("Index", "Filter", new { id = id });
            }

            return BadRequest("API'den veri alınamadı.");
        }

        [HttpGet]
        public IActionResult ClearFilter(int id)
        {
            HttpContext.Session.Remove("FilteredResults");

            return RedirectToAction("Index", "Filter", new { id = id });
        }
    }
}
