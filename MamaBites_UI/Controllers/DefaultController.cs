
using MamaBites_UI.Dtos.MealDtos;
using MamaBites_UI.Dtos.TitleDtos;
using MamaBites_UI.Dtos.UserDtos;
using MamaBites_UI.Filters;
using MamaBites_UI.Models;
using MamaBites_UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MamaBites_UI.Controllers
{
    [RestrictBranchAccess]
    public class DefaultController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly GlobalDataService _globalDataService;

        public DefaultController(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings, GlobalDataService globalDataService)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _globalDataService = globalDataService;
        }


        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync(_apiSettings.BaseUrl + "Titles");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultTitleDto>>(jsonData);
                _globalDataService.ImgUrl = values.Select(x => x.ImgUrl).FirstOrDefault();
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SearchMeal(string text1)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync(_apiSettings.BaseUrl + "Meals");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultMealDto>>(jsonData);

                var filteredValues = values
            .Where(v => v.Name != null && v.Name
                .IndexOf(text1, StringComparison.OrdinalIgnoreCase) >= 0)
            .ToList();

                if (filteredValues.Any())
                {
                    var firstMatchId = filteredValues.First().MealId; // İlk eşleşen öğenin id'si
                    return RedirectToAction("Index", "Filter", new { id = firstMatchId });
                }
            }
            return RedirectToAction("NoResults");
        }

        public IActionResult NoResults()
        {
            return View();
        }

        public async Task<IActionResult> SearchUser(string text2)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync(_apiSettings.BaseUrl + "Users");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultUserDto>>(jsonData);

                var foundUser = values.FirstOrDefault(u =>
            !string.IsNullOrEmpty(u.UserName) &&
            u.UserName.Equals(text2, StringComparison.OrdinalIgnoreCase));

                // Kullanıcı bulunduysa UserController'ın Index metoduna yönlendir
                if (foundUser != null)
                {
                    return RedirectToAction("Index", "User", new { id = foundUser.UserId });
                }

            }
            return RedirectToAction("NoResults");
        }
    }
}
