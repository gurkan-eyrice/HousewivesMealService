using MamaBites_UI.Dtos.UserDtos;
using MamaBites_UI.Models;
using MamaBites_UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace MamaBites_UI.ViewComponents.Layout
{
    public class _NavbarViewComponentPartial:ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly ILoginService _loginService;

        public _NavbarViewComponentPartial(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings, ILoginService loginService)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _loginService = loginService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var token = HttpContext.User.Claims.FirstOrDefault(x => x.Type == "mamabitestoken")?.Value;
            if (!string.IsNullOrEmpty(token))
            {
                var userId = _loginService.GetUserId;
                ViewBag.UserId = userId;
                var client = _httpClientFactory.CreateClient();
                var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Users/{userId}");

                if (responseMessage.IsSuccessStatusCode)
                {
                    var jsonData = await responseMessage.Content.ReadAsStringAsync();
                    var user = JsonConvert.DeserializeObject<GetByIdUserDto>(jsonData);
                    var firstName = user.Name;
                    var lastName = user.Surname;
                    var initials = firstName[0].ToString() + lastName[0].ToString();

                    ViewBag.UserInitials = initials;
                }
            }
            return View();
        }
    }
}
