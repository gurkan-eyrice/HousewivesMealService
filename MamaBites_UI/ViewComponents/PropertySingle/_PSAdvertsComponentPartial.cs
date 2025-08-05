using MamaBites_UI.Dtos.PSingleDtos;
using MamaBites_UI.Dtos.UserDtos;
using MamaBites_UI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace MamaBites_UI.ViewComponents.PropertySingle
{
    public class _PSAdvertsComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;

        public _PSAdvertsComponentPartial(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
        }
        public async Task<IViewComponentResult> InvokeAsync(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}PropertySingle/{id}");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var value = JsonConvert.DeserializeObject<GetByIdPSingleDto>(jsonData);

                var responseMessage2 = await client.GetAsync($"{_apiSettings.BaseUrl}Users/GetUserWithRoleId/{value.UserId}");
                if (responseMessage2.IsSuccessStatusCode)
                {
                    var jsonData2 = await responseMessage2.Content.ReadAsStringAsync();
                    var user = JsonConvert.DeserializeObject<GetByIdUserWithRoleIdDto>(jsonData2);
                    return View(user);
                }
            }
            return View();
        }
    }
}
