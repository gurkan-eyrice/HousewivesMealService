using MamaBites_UI.Dtos.MealDtos;
using MamaBites_UI.Dtos.TitleDtos;
using MamaBites_UI.Dtos.UserDtos;
using MamaBites_UI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace MamaBites_UI.ViewComponents.HomePage
{
    public class _DefaultTitleComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        public _DefaultTitleComponentPartial(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var client2 = _httpClientFactory.CreateClient();

            var responseMessage = await client.GetAsync(_apiSettings.BaseUrl + "Titles");
            var responseMessage2 = await client2.GetAsync(_apiSettings.BaseUrl + "Meals");
            var responseMessage3 = await client2.GetAsync(_apiSettings.BaseUrl + "Users");

            if (responseMessage.IsSuccessStatusCode && responseMessage2.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var jsonData2 = await responseMessage2.Content.ReadAsStringAsync();
                var jsonData3 = await responseMessage3.Content.ReadAsStringAsync();

                var titles = JsonConvert.DeserializeObject<List<ResultTitleDto>>(jsonData);
                var meals = JsonConvert.DeserializeObject<List<ResultMealDto>>(jsonData2);
                var users = JsonConvert.DeserializeObject<List<ResultUserDto>>(jsonData3);

                ViewBag.titlee = titles.Select(x => x.Title).FirstOrDefault();
                ViewBag.subTitle = titles.Select(x => x.SubTitle).FirstOrDefault();
                ViewBag.imgUrl = titles.Select(x => x.ImgUrl).FirstOrDefault();

                var model = new DefaultTitleViewModel
                {
                    Meals = meals,
                    Users = users
                };
                return View(new List<DefaultTitleViewModel> { model });
            }
            return View();
        }
    }
}
