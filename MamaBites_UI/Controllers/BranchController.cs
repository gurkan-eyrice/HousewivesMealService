using MamaBites_UI.Dtos.LocationDtos;
using MamaBites_UI.Dtos.UserDtos;
using MamaBites_UI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Text;

namespace MamaBites_UI.Controllers
{
    [Authorize(Roles = "1")]
    public class BranchController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;

        public BranchController(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
        }
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync(_apiSettings.BaseUrl + "Users/GetAllBranch");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultUserDto>>(jsonData);
                return View(values);
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> CreateBranch()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}GetLocation");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultCityDto>>(jsonData);
                return View(values);
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateBranch(CreateUserDto createUserDto, IFormFile PictureImage)
        {
            var passwordHasher = new PasswordHasher<object>();
            var newHashedPassword = passwordHasher.HashPassword(null, createUserDto.PasswordHash);
            createUserDto.PasswordHash = newHashedPassword;

            if (PictureImage != null)
            {
                // Dosya uzantısını al
                var fileExtension = Path.GetExtension(PictureImage.FileName);

                // Yeni dosya ismi oluştur
                string newName = Guid.NewGuid().ToString() + fileExtension;

                // Dosya yolu belirle
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "TitleImage", newName);

                // Dosya kaydetme işlemi
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await PictureImage.CopyToAsync(stream);
                }

                // Yüklenen resmin URL'sini DTO'ya ekleyin
                createUserDto.ImgUrl = "/TitleImage/" + newName;
            }
            createUserDto.Role = 4;
            createUserDto.Surname = "null";
            createUserDto.ConfirmCode = "null";
            createUserDto.BirthDate = DateTime.UtcNow;
            createUserDto.CreatedDate = DateTime.UtcNow;
            createUserDto.UpdatedDate = DateTime.UtcNow;
            createUserDto.IsConfirm = true;
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createUserDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");

            var responseMessage = await client.PostAsync($"{_apiSettings.BaseUrl}Users", stringContent);

            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            else
            {
                var errorContent = await responseMessage.Content.ReadAsStringAsync();

                var error = $"Hata Kodu: {(int)responseMessage.StatusCode} - {responseMessage.StatusCode}<br/>Hata Mesajı: {errorContent}";
                Debug.WriteLine(error);
                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> UpdateBranch(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var userTask = client.GetAsync($"{_apiSettings.BaseUrl}Users/GetUserWithRoleId/{id}");
            var cityTask = client.GetAsync($"{_apiSettings.BaseUrl}GetLocation");

            await Task.WhenAll(userTask, cityTask);

            UpdateUserDto user = null;
            if (userTask.Result.IsSuccessStatusCode)
            {
                var userJson = await userTask.Result.Content.ReadAsStringAsync();
                user = JsonConvert.DeserializeObject<UpdateUserDto>(userJson);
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
        public async Task<IActionResult> UpdateBranch(SettingsInfoViewModel model)
        {
            if (!string.IsNullOrEmpty(model.User.PasswordHashInput))
            {
                var passwordHasher = new PasswordHasher<object>();
                var newHashedPassword = passwordHasher.HashPassword(null, model.User.PasswordHashInput);
                model.User.PasswordHash = newHashedPassword;
            }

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
                return RedirectToAction("Index");
            }

            var errorContent = await responseMessage.Content.ReadAsStringAsync();

            var error = $"Hata Kodu: {(int)responseMessage.StatusCode} - {responseMessage.StatusCode}<br/>Hata Mesajı: {errorContent}";
            Debug.WriteLine(error);
            return View();
        }

        public async Task<IActionResult> IsActiveIsFalse(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Users/IsActiveIsFalse/" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        public async Task<IActionResult> IsActiveIsTrue(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Users/IsActiveIsTrue/" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        public async Task<IActionResult> DeleteBranch(int id)
        {
            var client = _httpClientFactory.CreateClient();

            var responseMessage2 = await client.GetAsync($"{_apiSettings.BaseUrl}Users/{id}");
            if (responseMessage2.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage2.Content.ReadAsStringAsync();
                var value = JsonConvert.DeserializeObject<GetByIdUserDto>(jsonData);

                if (!string.IsNullOrEmpty(value.ImgUrl))
                {
                    var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", value.ImgUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }
            }

            var responseMessage = await client.DeleteAsync($"{_apiSettings.BaseUrl}Users/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }
    }
}
