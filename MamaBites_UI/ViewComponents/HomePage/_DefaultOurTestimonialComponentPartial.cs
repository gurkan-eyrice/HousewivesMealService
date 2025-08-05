using MamaBites_UI.Dtos.TestimonialDtos;
using MamaBites_UI.Dtos.TestimonialPartDtos;
using MamaBites_UI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace MamaBites_UI.ViewComponents.HomePage
{
    public class _DefaultOurTestimonialComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        public _DefaultOurTestimonialComponentPartial(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var client2 = _httpClientFactory.CreateClient();

            var responseMessage = await client.GetAsync(_apiSettings.BaseUrl + "TestimonialPart");
            var responseMessage2 = await client2.GetAsync(_apiSettings.BaseUrl + "Testimonial");
            
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var jsonData2 = await responseMessage2.Content.ReadAsStringAsync();

                var value = JsonConvert.DeserializeObject<List<ResultTestimonialPartDto>>(jsonData);
                var value2 = JsonConvert.DeserializeObject<List<ResultTestimonialDto>>(jsonData2);

                ViewBag.titlee = value.Select(x => x.Title).FirstOrDefault();
                ViewBag.subTitle = value.Select(x => x.SubTitle).FirstOrDefault();
                ViewBag.customerNumber = value.Select(x => x.CustomerNumber).FirstOrDefault().ToString("N0");
                ViewBag.numberName = value.Select(x => x.NumberName).FirstOrDefault();
                ViewBag.imgUrl = value.Select(x => x.ImgUrl).FirstOrDefault();
                return View(value2);
            }
            return View();
        }
    }
}
