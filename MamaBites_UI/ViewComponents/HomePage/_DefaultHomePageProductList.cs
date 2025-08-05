using MamaBites_UI.Dtos.MealDtos;
using MamaBites_UI.Dtos.PMealDtos;
using MamaBites_UI.Dtos.TitleDtos;
using MamaBites_UI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace MamaBites_UI.ViewComponents.HomePage
{
    public class _DefaultHomePageProductList : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;

        public _DefaultHomePageProductList(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var client2 = _httpClientFactory.CreateClient();

            var responseMessage = await client.GetAsync(_apiSettings.BaseUrl + "PMeal");
            var responseMessage2 = await client2.GetAsync(_apiSettings.BaseUrl + "Meals");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var jsonData2 = await responseMessage2.Content.ReadAsStringAsync();

                var value = JsonConvert.DeserializeObject<List<ResultPMealDto>>(jsonData);
                var value2 = JsonConvert.DeserializeObject<List<ResultMealDto>>(jsonData2);

                ViewBag.titlee = value.Select(x => x.Title).FirstOrDefault();
                ViewBag.subTitle = value.Select(x => x.SubTitle).FirstOrDefault();

                return View(value2);
            }
            return View();
        }
    }
}
