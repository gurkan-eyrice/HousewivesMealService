using MamaBites_UI.Dtos.AboutPageAboutUsDtos;
using MamaBites_UI.Dtos.AboutPageSubFeatureDtos;
using MamaBites_UI.Dtos.AboutPageTotalNumbersDtos;
using MamaBites_UI.Dtos.AboutPageWhyUsDtos;
using MamaBites_UI.Dtos.AboutPageWhyUsSubFeatureDtos;
using MamaBites_UI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Text;

namespace MamaBites_UI.Controllers
{
    [Authorize(Roles = "1")]
    public class AAboutController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;

        public AAboutController(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
        }

        public IActionResult Index()
        {
            return View();
        }



        [HttpGet]
        public async Task<IActionResult> UpdateAAboutAboutUs(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}AboutPageAboutUs/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdateAboutPageAboutUsDto>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> UpdateAAboutAboutUs(UpdateAboutPageAboutUsDto updateAboutPageAboutUsDto, IFormFile PictureImage, IFormFile VideoFile)
        {
            if (PictureImage != null)
            {
                // Eski resmi sil
                if (!string.IsNullOrEmpty(updateAboutPageAboutUsDto.ImgUrl))
                {
                    var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", updateAboutPageAboutUsDto.ImgUrl.TrimStart('/'));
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
                updateAboutPageAboutUsDto.ImgUrl = "/TitleImage/" + newName;  // URL formatı
            }

            if (VideoFile != null)
            {
                // Eski videoyu sil
                if (!string.IsNullOrEmpty(updateAboutPageAboutUsDto.VideoUrl))
                {
                    var oldVideoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", updateAboutPageAboutUsDto.VideoUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldVideoPath))
                    {
                        System.IO.File.Delete(oldVideoPath); // Eski videoyu sil
                    }
                }

                // Yeni video dosya adını oluştur
                var videoExtension = Path.GetExtension(VideoFile.FileName);
                string newVideoName = Guid.NewGuid().ToString() + videoExtension;
                string videoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "VideoUploads", newVideoName);

                // Videoyu sunucuya kaydet
                using (var stream = new FileStream(videoPath, FileMode.Create))
                {
                    await VideoFile.CopyToAsync(stream);
                }

                // DTO'ya videonun URL'sini ekleyin
                updateAboutPageAboutUsDto.VideoUrl = "/VideoUploads/" + newVideoName;
            }

            // API'ye JSON gönderme
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateAboutPageAboutUsDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");

            // API'ye PUT isteği gönder
            var responseMessage = await client.PutAsync($"{_apiSettings.BaseUrl}AboutPageAboutUs/", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }



        [HttpGet]
        public IActionResult CreateSubFeature()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateSubFeature(CreateAboutPageSubFeatureDto createAboutPageSubFeatureDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createAboutPageSubFeatureDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync($"{_apiSettings.BaseUrl}AboutPageSubFeature", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        public async Task<IActionResult> DeleteSubFeature(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.DeleteAsync($"{_apiSettings.BaseUrl}AboutPageSubFeature/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> UpdateSubFeature(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}AboutPageSubFeature/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdateAboutPageSubFeatureDto>(jsonData);
                return View(values);
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateSubFeature(UpdateAboutPageSubFeatureDto updateAboutPageSubFeatureDto)
        {

            // API'ye JSON gönderme
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateAboutPageSubFeatureDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");

            // API'ye PUT isteği gönder
            var responseMessage = await client.PutAsync($"{_apiSettings.BaseUrl}AboutPageSubFeature/", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        public async Task<IActionResult> IsActiveIsFalse(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}AboutPageSubFeature/IsActiveIsFalse/" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        public async Task<IActionResult> IsActiveIsTrue(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}AboutPageSubFeature/IsActiveIsTrue/" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }



        [HttpGet]
        public async Task<IActionResult> UpdateWhyUs(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}AboutPageWhyUs/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdateAboutPageWhyUsDto>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> UpdateWhyUs(UpdateAboutPageWhyUsDto updateAboutPageWhyUsDto, IFormFile PictureImage)
        {
            if (PictureImage != null)
            {
                // Eski resmi sil
                if (!string.IsNullOrEmpty(updateAboutPageWhyUsDto.ImgUrl))
                {
                    var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", updateAboutPageWhyUsDto.ImgUrl.TrimStart('/'));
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
                updateAboutPageWhyUsDto.ImgUrl = "/TitleImage/" + newName;  // URL formatı
            }

            // API'ye JSON gönderme
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateAboutPageWhyUsDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");

            // API'ye PUT isteği gönder
            var responseMessage = await client.PutAsync($"{_apiSettings.BaseUrl}AboutPageWhyUs/", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }



        [HttpGet]
        public IActionResult CreateWhyUsSubFeature()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateWhyUsSubFeature(CreateAboutPageWhyUsSubFeatureDto createAboutPageWhyUsSubFeatureDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createAboutPageWhyUsSubFeatureDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync($"{_apiSettings.BaseUrl}AboutPageWhyUsSubFeature", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return Redirect("/AAbout/Index#whyUsDescriptionTable");
            }
            return View();
        }

        public async Task<IActionResult> DeleteWhyUsSubFeature(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.DeleteAsync($"{_apiSettings.BaseUrl}AboutPageWhyUsSubFeature/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> UpdateWhyUsSubFeature(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}AboutPageWhyUsSubFeature/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdateAboutPageWhyUsSubFeatureDto>(jsonData);
                return View(values);
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateWhyUsSubFeature(UpdateAboutPageWhyUsSubFeatureDto updateAboutPageWhyUsSubFeatureDto)
        {

            // API'ye JSON gönderme
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateAboutPageWhyUsSubFeatureDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");

            // API'ye PUT isteği gönder
            var responseMessage = await client.PutAsync($"{_apiSettings.BaseUrl}AboutPageWhyUsSubFeature/", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        public async Task<IActionResult> IsActiveIsFalseWhyUS(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}AboutPageWhyUsSubFeature/IsActiveIsFalse/" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        public async Task<IActionResult> IsActiveIsTrueWhyUs(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}AboutPageWhyUsSubFeature/IsActiveIsTrue/" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }



        public IActionResult CreateTotalNumbers()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateTotalNumbers(CreateAboutPageTotalNumbersDto createAboutPageTotalNumbersDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createAboutPageTotalNumbersDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync($"{_apiSettings.BaseUrl}AboutPageTotalNumbers", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return Redirect("/AAbout/Index#numberTable");
            }
            return View();
        }

        public async Task<IActionResult> DeleteTotalNumbers(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.DeleteAsync($"{_apiSettings.BaseUrl}AboutPageTotalNumbers/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> UpdateTotalNumbers(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}AboutPageTotalNumbers/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdateAboutPageTotalNumbersDto>(jsonData);
                return View(values);
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateTotalNumbers(UpdateAboutPageTotalNumbersDto updateAboutPageTotalNumbersDto)
        {

            // API'ye JSON gönderme
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateAboutPageTotalNumbersDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");

            // API'ye PUT isteği gönder
            var responseMessage = await client.PutAsync($"{_apiSettings.BaseUrl}AboutPageTotalNumbers/", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        public async Task<IActionResult> IsActiveIsFalseTotalNumbers(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}AboutPageTotalNumbers/IsActiveIsFalse/" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        public async Task<IActionResult> IsActiveIsTrueTotalNumbers(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}AboutPageTotalNumbers/IsActiveIsTrue/" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }
    }
}
