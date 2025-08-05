using MamaBites_UI.Dtos.UserDtos;
using MamaBites_UI.Models;
using MamaBites_UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net.Http;

namespace MamaBites_UI.ViewComponents.AdminLayout
{
    public class _AdminLayoutSidebarComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly ILoginService _loginService;

        public _AdminLayoutSidebarComponentPartial(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings, ILoginService loginService)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _loginService = loginService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = _loginService.GetUserId;
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync(_apiSettings.BaseUrl + "Users/GetAllUserWaiter");
            var responseMessage2 = await client.GetAsync(_apiSettings.BaseUrl + "Users/GetUserWithRoleId/" + userId );

            if (responseMessage.IsSuccessStatusCode && responseMessage2.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var jsonData2 = await responseMessage2.Content.ReadAsStringAsync();

                var user = JsonConvert.DeserializeObject<GetByIdUserWithRoleIdDto>(jsonData2);
                var values = JsonConvert.DeserializeObject<List<ResultUserWithRoleIdDto>>(jsonData);

                ViewBag.UserCount = values?.Count ?? 0;
                ViewBag.UserName = user.UserName;
                ViewBag.ImgUrl = user.ImgUrl;
                return View(values);
            }
            return View();
        }
    }
}
