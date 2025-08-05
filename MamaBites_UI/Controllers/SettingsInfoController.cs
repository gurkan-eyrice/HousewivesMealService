using MamaBites_UI.Dtos.LocationDtos;
using MamaBites_UI.Dtos.UserDtos;
using MamaBites_UI.Filters;
using MamaBites_UI.Models;
using MamaBites_UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;

namespace MamaBites_UI.Controllers
{
    [RestrictBranchAccess]
    public class SettingsInfoController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly ILoginService _loginService;

        public SettingsInfoController(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings, ILoginService loginService)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _loginService = loginService;
        }
        public async Task<IActionResult> Index()
        {
            var userId = _loginService.GetUserId;
            var client = _httpClientFactory.CreateClient();

            var userTask = client.GetAsync($"{_apiSettings.BaseUrl}Users/GetUserWithRoleId/{userId}");
            var cityTask = client.GetAsync($"{_apiSettings.BaseUrl}GetLocation");

            await Task.WhenAll(userTask, cityTask);


            UpdateUserDto user = null;
            if (userTask.Result.IsSuccessStatusCode)
            {
                var userJson = await userTask.Result.Content.ReadAsStringAsync();
                user = JsonConvert.DeserializeObject<UpdateUserDto>(userJson);

                if (user.PhoneNumber.StartsWith("+90"))
                {
                    user.PhoneNumber = user.PhoneNumber.Substring(3);
                }
            }

            List<ResultCityDto> cities = new List<ResultCityDto>();
            if (cityTask.Result.IsSuccessStatusCode)
            {
                var cityJson = await cityTask.Result.Content.ReadAsStringAsync();
                cities = JsonConvert.DeserializeObject<List<ResultCityDto>>(cityJson);
            }

            var model = new SettingsInfoViewModel
            {
                User = user,
                Cities = cities
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateInfo(SettingsInfoViewModel model)
        {
            if (model.User.PictureImage != null)
            {
                // Eski resmi sil
                if (!string.IsNullOrEmpty(model.User.ImgUrl))
                {
                    var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", model.User.ImgUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath); // Eski resmi sil
                    }
                }

                // Dosya uzantısını al
                var fileExtension = Path.GetExtension(model.User.PictureImage.FileName);

                // Yeni dosya ismi oluştur
                string newName = Guid.NewGuid().ToString() + fileExtension;

                // Dosya yolu
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "TitleImage", newName);

                // Dosya kaydetme işlemi
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    // Asenkron kopyalama işlemi için await kullanmalısınız
                    await model.User.PictureImage.CopyToAsync(stream);
                }

                // Yüklenen resmin URL'sini DTO'ya ekleyin
                model.User.ImgUrl = "/TitleImage/" + newName;  // URL formatı
            }
            model.User.UpdatedDate = DateTime.UtcNow;
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(model.User);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PutAsync($"{_apiSettings.BaseUrl}Users/", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {

                return Json(new { success = true, message = "Bilgiler Güncellendi" });
            }

            return View();
        }
    }
}
