using MamaBites_UI.Dtos.ServiceDtos;
using MamaBites_UI.Dtos.WhoWeAreDtos;
using MamaBites_UI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Text;

namespace MamaBites_UI.Controllers
{
    [Authorize(Roles = "1")]
    public class WhoWeAreController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;

        public WhoWeAreController(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> UpdateWhoWeAreWhoWeAre(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}WhoWeAre/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdateWhoWeAreDto>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> UpdateWhoWeAreWhoWeAre(UpdateWhoWeAreDto updateWhoWeAreDto, IFormFile PictureImage)
        {
            if (PictureImage != null)
            {
                // Eski resmi sil
                if (!string.IsNullOrEmpty(updateWhoWeAreDto.ImgUrl))
                {
                    var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", updateWhoWeAreDto.ImgUrl.TrimStart('/'));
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
                updateWhoWeAreDto.ImgUrl = "/TitleImage/" + newName;  // URL formatı
            }

            // API'ye JSON gönderme
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateWhoWeAreDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");

            // API'ye PUT isteği gönder
            var responseMessage = await client.PutAsync($"{_apiSettings.BaseUrl}WhoWeAre/", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            return View();
        }

        [HttpGet]
        public IActionResult CreateWhoWeAreDetail()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateWhoWeAreDetail(CreateServiceDto createServiceDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createServiceDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync($"{_apiSettings.BaseUrl}Services", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return Redirect("/WhoWeAre/Index#serviceTable");
            }
            return View();
        }

        public async Task<IActionResult> DeleteWhoWeAreDetail(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.DeleteAsync($"{_apiSettings.BaseUrl}Services/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> UpdateWhoWeAreDetail(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Services/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdateServiceDto>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> UpdateWhoWeAreDetail(UpdateServiceDto updateServiceDto)
        {
            // API'ye JSON gönderme
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateServiceDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");

            // API'ye PUT isteği gönder
            var responseMessage = await client.PutAsync($"{_apiSettings.BaseUrl}Services/", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            return View();
        }

        public async Task<IActionResult> ServiceStatusIsFalse(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Services/ServiceStatusIsFalse/" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }
        public async Task<IActionResult> ServiceStatusIsTrue(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Services/ServiceStatusIsTrue/" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

    }
}
