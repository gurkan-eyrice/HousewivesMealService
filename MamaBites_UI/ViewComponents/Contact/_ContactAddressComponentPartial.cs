using MamaBites_UI.Dtos.FooterDtos;
using MamaBites_UI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace MamaBites_UI.ViewComponents.Contact
{
    public class _ContactAddressComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        public _ContactAddressComponentPartial(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync(_apiSettings.BaseUrl + "Footer");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var value = JsonConvert.DeserializeObject<List<ResultFooterDto>>(jsonData);

                ViewBag.address = value.Select(x => x.Address).FirstOrDefault();
                ViewBag.phoneNumber = value.Select(x => x.PhoneNumber).FirstOrDefault();
                ViewBag.telNumber = value.Select(x => x.TelNumber).FirstOrDefault();
                ViewBag.mail = value.Select(x => x.Mail).FirstOrDefault();
                ViewBag.locationUrl1 = value.Select(x => x.LocationUrl).FirstOrDefault().Replace("iframe src=\"", "").Split("\"")[0];
            }
            return View();
        }
    }
}
