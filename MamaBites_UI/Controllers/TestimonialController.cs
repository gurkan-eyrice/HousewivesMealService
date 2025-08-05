using MamaBites_UI.Dtos.LogoDtos;
using MamaBites_UI.Dtos.TestimonialDtos;
using MamaBites_UI.Dtos.TestimonialPartDtos;
using MamaBites_UI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Text;

namespace MamaBites_UI.Controllers
{
    [Authorize(Roles = "1")]
    public class TestimonialController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;

        public TestimonialController(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> UpdateTestimonialPart(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}TestimonialPart/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdateTestimonialPartDto>(jsonData);
                return View(values);
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateTestimonialPart(UpdateTestimonialPartDto updateTestimonialPartDto, IFormFile PictureImage)
        {
            if (PictureImage != null)
            {
                // Eski resmi sil
                if (!string.IsNullOrEmpty(updateTestimonialPartDto.ImgUrl))
                {
                    var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", updateTestimonialPartDto.ImgUrl.TrimStart('/'));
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
                updateTestimonialPartDto.ImgUrl = "/TitleImage/" + newName;  // URL formatı
            }

            // API'ye JSON gönderme
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateTestimonialPartDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");

            // API'ye PUT isteği gönder
            var responseMessage = await client.PutAsync($"{_apiSettings.BaseUrl}TestimonialPart/", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            return View();
        }

        [HttpGet]
        public IActionResult CreateTestimonial()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateTestimonial(CreateTestimonialDto createTestimonialDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createTestimonialDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync($"{_apiSettings.BaseUrl}Testimonial", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return Redirect("/Testimonial/Index#testimonialTable");
            }
            return View();
        }

        public async Task<IActionResult> DeleteTestimonial(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.DeleteAsync($"{_apiSettings.BaseUrl}Testimonial/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> UpdateTestimonial(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Testimonial/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdateTestimonialDto>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> UpdateTestimonial(UpdateTestimonialDto updateTestimonialDto)
        {
            // API'ye JSON gönderme
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateTestimonialDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");

            // API'ye PUT isteği gönder
            var responseMessage = await client.PutAsync($"{_apiSettings.BaseUrl}Testimonial/", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            return View();
        }

        public async Task<IActionResult> IsActiveIsFalseTestimonial(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Testimonial/IsActiveIsFalse/" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }
        public async Task<IActionResult> IsActiveIsTrueTestimonial(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Testimonial/IsActiveIsTrue/" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpGet]
        public IActionResult CreateLogo()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateLogo(CreateLogoDto createLogoDto, IFormFile PictureImage)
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
                createLogoDto.Url = "/TitleImage/" + newName;
            }
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createLogoDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync($"{_apiSettings.BaseUrl}Logo", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return Redirect("/Testimonial/Index#logoTable");
            }
            return View();
        }

        public async Task<IActionResult> DeleteLogo(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.DeleteAsync($"{_apiSettings.BaseUrl}Logo/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> UpdateLogo(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Logo/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdateLogoDto>(jsonData);
                return View(values);
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateLogo(UpdateLogoDto updateLogoDto, IFormFile PictureImage)
        {
            if (PictureImage != null)
            {

                if (!string.IsNullOrEmpty(updateLogoDto.Url))
                {
                    var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", updateLogoDto.Url.TrimStart('/'));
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
                updateLogoDto.Url = "/TitleImage/" + newName;  // URL formatı
            }

            // API'ye JSON gönderme
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateLogoDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");

            // API'ye PUT isteği gönder
            var responseMessage = await client.PutAsync($"{_apiSettings.BaseUrl}Logo/", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            return View();
        }

        public async Task<IActionResult> IsActiveIsFalseLogo(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Logo/IsActiveIsFalse/" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        public async Task<IActionResult> IsActiveIsTrueLogo(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Logo/IsActiveIsTrue/" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }
    }
}
