using MamaBites_UI.Dtos.AboutPageWhyUsDtos;
using MamaBites_UI.Dtos.AboutPageWhyUsSubFeatureDtos;
using MamaBites_UI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace MamaBites_UI.ViewComponents.AboutUs
{
    public class _AboutWhyUsComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;

        public _AboutWhyUsComponentPartial(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var client2 = _httpClientFactory.CreateClient();

            var responseMessage = await client.GetAsync(_apiSettings.BaseUrl + "AboutPageWhyUs");
            var responseMessage2 = await client2.GetAsync(_apiSettings.BaseUrl + "AboutPageWhyUsSubFeature");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var jsonData2 = await responseMessage2.Content.ReadAsStringAsync();

                var value = JsonConvert.DeserializeObject<List<ResultAboutPageWhyUsDto>>(jsonData);
                var value2 = JsonConvert.DeserializeObject<List<ResultAboutPageWhyUsSubFeatureDto>>(jsonData2);

                ViewBag.titlee = value.Select(x => x.Title).FirstOrDefault();
                ViewBag.subTitle = value.Select(x => x.SubTitle).FirstOrDefault();
                ViewBag.description1 = value.Select(x => x.Description1).FirstOrDefault();
                ViewBag.imgUrl = value.Select(x => x.ImgUrl).FirstOrDefault();

                return View(value2);
            }
            return View();
        }
    }
}
