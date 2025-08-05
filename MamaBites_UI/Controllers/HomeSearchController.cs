using MamaBites_UI.Dtos.MealDtos;
using MamaBites_UI.Dtos.PMealDtos;
using MamaBites_UI.Dtos.PSingleDtos;
using MamaBites_UI.Dtos.TitleDtos;
using MamaBites_UI.Models;
using MamaBites_UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace MamaBites_UI.Controllers
{
    [Authorize(Roles = "1")]
    public class HomeSearchController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;

        public HomeSearchController(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings, ILoginService loginService)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> UpdateHomeSearchTitle(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Titles/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdateTitleDto>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> UpdateHomeSearchTitle(UpdateTitleDto updateTitleDto, IFormFile PictureImage)
        {
            if (PictureImage != null)
            {
                // Eski resmi sil
                if (!string.IsNullOrEmpty(updateTitleDto.ImgUrl))
                {
                    var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", updateTitleDto.ImgUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath); // Eski resmi sil
                    }
                }

                // Dosya uzantısını al
                var fileExtension = Path.GetExtension(PictureImage.FileName);

                // Yeni dosya ismi oluştur
                string newName = Guid.NewGuid().ToString() + fileExtension;

                // Dosya yolu
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "TitleImage", newName);

                // Dosya kaydetme işlemi
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    // Asenkron kopyalama işlemi için await kullanmalısınız
                    await PictureImage.CopyToAsync(stream);
                }

                // Yüklenen resmin URL'sini DTO'ya ekleyin
                updateTitleDto.ImgUrl = "/TitleImage/" + newName;  // URL formatı
            }

            // API'ye JSON gönderme
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateTitleDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");

            // API'ye PUT isteği gönder
            var responseMessage = await client.PutAsync($"{_apiSettings.BaseUrl}Titles/", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> UpdateHomeSearchPMeal(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}PMeal/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdatePMealDto>(jsonData);
                return View(values);
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateHomeSearchPMeal(UpdatePMealDto updatePMealDto)
        {
            // API'ye JSON gönderme
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updatePMealDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");

            // API'ye PUT isteği gönder
            var responseMessage = await client.PutAsync($"{_apiSettings.BaseUrl}PMeal/", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            return View();
        }

        [HttpGet]
        public IActionResult CreateHomeSearchMeal()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateHomeSearchMeal(CreateMealDto createMealDto, IFormFile PictureImage)
        {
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
                createMealDto.Url = "/TitleImage/" + newName;
            }
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createMealDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync($"{_apiSettings.BaseUrl}Meals", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return Redirect("/HomeSearch/Index#mealTable");
            }
            return View();
        }

        public async Task<IActionResult> DeleteHomeSearchMeal(int id)
        {
            var client = _httpClientFactory.CreateClient();

            var responseMessage4 = await client.GetAsync($"{_apiSettings.BaseUrl}PropertySingle/GetPSingleByMealAsync?id={id}");
            if (responseMessage4.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage4.Content.ReadAsStringAsync();
                var value = JsonConvert.DeserializeObject<List<ResultPSingleWithImagesDto>>(jsonData);

                if(value != null && value.Any())
                {
                    TempData["ErrorMessageAmenities"] = "Bu yemek türüne bağlı içerikler bulunduğu için silinemez.";
                    return RedirectToAction("Index");
                }
                else
                {
                    var responseMessage2 = await client.GetAsync($"{_apiSettings.BaseUrl}Meals/{id}");
                    if (responseMessage2.IsSuccessStatusCode)
                    {
                        var jsonData2 = await responseMessage2.Content.ReadAsStringAsync();
                        var value2 = JsonConvert.DeserializeObject<GetByIdMealDto>(jsonData2);

                        if (!string.IsNullOrEmpty(value2.Url))
                        {
                            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", value2.Url.TrimStart('/'));
                            if (System.IO.File.Exists(oldFilePath))
                            {
                                System.IO.File.Delete(oldFilePath);
                            }
                        }
                    }

                    var responseMessage3 = await client.DeleteAsync($"{_apiSettings.BaseUrl}AmenitiesSub/DeleteAmenitiesByMealIdAsync/{id}");
                    var responseMessage = await client.DeleteAsync($"{_apiSettings.BaseUrl}Meals/{id}");
                    if (responseMessage.IsSuccessStatusCode)
                    {
                        return RedirectToAction("Index");
                    }
                }
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> UpdateHomeSearchMeal(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Meals/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdateMealDto>(jsonData);
                return View(values);
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateHomeSearchMeal(UpdateMealDto updateMealDto, IFormFile PictureImage)
        {
            if (PictureImage != null)
            {

                if (!string.IsNullOrEmpty(updateMealDto.Url))
                {
                    var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", updateMealDto.Url.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath); // Eski resmi sil
                    }
                }

                // Dosya uzantısını al
                var fileExtension = Path.GetExtension(PictureImage.FileName);

                // Yeni dosya ismi oluştur
                string newName = Guid.NewGuid().ToString() + fileExtension;

                // Dosya yolu
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "TitleImage", newName);

                // Dosya kaydetme işlemi
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    // Asenkron kopyalama işlemi için await kullanmalısınız
                    await PictureImage.CopyToAsync(stream);
                }

                // Yüklenen resmin URL'sini DTO'ya ekleyin
                updateMealDto.Url = "/TitleImage/" + newName;  // URL formatı
            }

            // API'ye JSON gönderme
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateMealDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");

            // API'ye PUT isteği gönder
            var responseMessage = await client.PutAsync($"{_apiSettings.BaseUrl}Meals/", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            return View();
        }

        public async Task<IActionResult> IsActiveIsFalse(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Meals/IsActiveIsFalse/" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        public async Task<IActionResult> IsActiveIsTrue(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Meals/IsActiveIsTrue/" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        public async Task<IActionResult> IsPopularIsFalse(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Meals/IsPopularIsFalse/" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        public async Task<IActionResult> IsPopularIsTrue(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Meals/IsPopularIsTrue/" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSelectedAmenities(List<int> amenityIds)
        {
            if (amenityIds == null || !amenityIds.Any())
            {
                return RedirectToAction("Index");
            }

            var client = _httpClientFactory.CreateClient();

            foreach (var id in amenityIds)
            {
                var response = await client.DeleteAsync($"{_apiSettings.BaseUrl}AmenitiesSub/{id}");
            }

            return Redirect("/HomeSearch/Index#mealTable");
        }

        [HttpPost]
        public async Task<IActionResult> AddAmenities(int MealId, string AmenitiesString)
        {
            if (string.IsNullOrWhiteSpace(AmenitiesString))
            {
                return RedirectToAction("Index");
            }
            var client = _httpClientFactory.CreateClient();

            var AmenityNames = AmenitiesString.Split(',', StringSplitOptions.RemoveEmptyEntries);

            foreach (var name in AmenityNames)
            {
                var requestBody = new
                {
                    MealId = MealId,
                    AmenitiesSubName = name
                };

                var jsonContent = JsonConvert.SerializeObject(requestBody);

                StringContent stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await client.PostAsync($"{_apiSettings.BaseUrl}AmenitiesSub/", stringContent);

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = $"'{name}' adlı malzeme eklenirken hata oluştu.";
                }
            }

            return Redirect("/HomeSearch/Index#mealTable");
        }
    }
}
