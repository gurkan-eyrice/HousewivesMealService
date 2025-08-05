using MamaBites_UI.Dtos.UserDtos;
using MamaBites_UI.Filters;
using MamaBites_UI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace MamaBites_UI.Controllers
{
    [RestrictBranchAccess]
    public class UserCustomerController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;

        public UserCustomerController(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
        }
        public async Task<IActionResult> Index(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Users/GetUserWithRoleId/{id}");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var user = JsonConvert.DeserializeObject<GetByIdUserWithRoleIdDto>(jsonData);
                if (string.IsNullOrEmpty(user.ImgUrl) || user.ImgUrl.ToLower() == "null")
                {
                    user.ImgUrl = "~/starter/images/1.jpg"; // Varsayılan görsel yolu
                }
                return View(user);
            }
            return View();
        }
    }
}
