using MamaBites_UI.Dtos.UserDtos;
using MamaBites_UI.Filters;
using MamaBites_UI.Models;
using MamaBites_UI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;

namespace MamaBites_UI.Controllers
{
    [RestrictBranchAccess]
    public class SettingsPasswordController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly ILoginService _loginService;

        public SettingsPasswordController(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings, ILoginService loginService)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _loginService = loginService;
        }
        public async Task<IActionResult> Index()
        {
            var userId = _loginService.GetUserId;
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Users/GetUserWithRoleId/{userId}");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var user = JsonConvert.DeserializeObject<UpdateUserDto>(jsonData);
                return View(user);
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UpdatePassword(UpdateUserDto updateUserDto, string currentPassword, string newPassword)
        {
            var passwordHasher = new PasswordHasher<object>(); // veya PasswordHasher<User> sınıfını kullanabilirsiniz
            var result = passwordHasher.VerifyHashedPassword(null, updateUserDto.PasswordHash, currentPassword);

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("CurrentPassword", "Mevcut şifre hatalı.");
                return RedirectToAction("Index");
            }

            var newHashedPassword = passwordHasher.HashPassword(null, newPassword);
            updateUserDto.PasswordHash = newHashedPassword;
            updateUserDto.UpdatedDate = DateTime.UtcNow;

            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateUserDto);
            Console.WriteLine(jsonData);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PutAsync($"{_apiSettings.BaseUrl}Users/", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {

                return Json(new { success = true, message = "Şifre Değiştirildi" });
            }

            return View();
        }
    }
}
