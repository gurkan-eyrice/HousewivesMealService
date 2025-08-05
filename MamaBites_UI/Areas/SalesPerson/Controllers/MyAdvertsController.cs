using MamaBites_UI.Areas.SalesPerson.ViewModels;
using MamaBites_UI.Dtos.AmenitiesSubDtos;
using MamaBites_UI.Dtos.MealDtos;
using MamaBites_UI.Dtos.PSingleAmenitiesDtos;
using MamaBites_UI.Dtos.PSingleDtos;
using MamaBites_UI.Dtos.PSingleImgDtos;
using MamaBites_UI.Models;
using MamaBites_UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Text;

namespace MamaBites_UI.Areas.SalesPerson.Controllers
{
    [Authorize(Roles = "2")]
    [Area("SalesPerson")]
    public class MyAdvertsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly ILoginService _loginService;

        public MyAdvertsController(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings, ILoginService loginService)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _loginService = loginService;
        }


        public async Task<IActionResult> Index()
        {
            var userId = _loginService.GetUserId;
            var user = User.Claims;

            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}PropertySingle/GetPSingleWithImagesAsync?id={userId}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var pSingleDetails = JsonConvert.DeserializeObject<List<ResultPSingleWithImagesDto>>(jsonData);

                return View(pSingleDetails);
            }

            return View(new List<ResultPSingleWithImagesDto>());
        }

        [HttpGet]
        public async Task<IActionResult> GetAmenitiesByMealId(int mealId)
        {
            var client2 = _httpClientFactory.CreateClient();
            var responseMessage2 = await client2.GetAsync($"{_apiSettings.BaseUrl}AmenitiesSub/GetAmenitiesSubWithMealId?id={mealId}");

            var jsonData2 = await responseMessage2.Content.ReadAsStringAsync();
            var values2 = JsonConvert.DeserializeObject<List<ResultAmenitiesSubDto>>(jsonData2);

            var amenitiesSubValues = values2.Select(x => new
            {
                id = x.AmenitiesSubId,
                name = x.AmenitiesSubName
            }).ToList();
            return Json(amenitiesSubValues);
        }

        [HttpPost]
        public async Task<IActionResult> PostAmenitiesByPSId(int PSId, string AmenityNamesString)
        {
            if (string.IsNullOrWhiteSpace(AmenityNamesString))
            {
                return RedirectToAction("Index");
            }
            var client = _httpClientFactory.CreateClient();

            var AmenityNames = AmenityNamesString.Split(',', StringSplitOptions.RemoveEmptyEntries);

            foreach (var name in AmenityNames)
            {
                var requestBody = new
                {
                    PSId = PSId,
                    AmenitiesName = name
                };

                var jsonContent = JsonConvert.SerializeObject(requestBody);

                StringContent stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await client.PostAsync($"{_apiSettings.BaseUrl}PSingleAmenities/", stringContent);

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = $"'{name}' adlı malzeme eklenirken hata oluştu.";
                }
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSelectedAmenities(List<int> amenityIds)
        {
            if (amenityIds == null || !amenityIds.Any())
            {
                // Gerekirse kullanıcıya bilgi ver
                return RedirectToAction("Index");
            }

            var client = _httpClientFactory.CreateClient();

            foreach (var id in amenityIds)
            {
                var response = await client.DeleteAsync($"{_apiSettings.BaseUrl}PSingleAmenities/{id}");
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> CreatePSingle()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Meals");

            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<ResultMealDto>>(jsonData);

            List<SelectListItem> mealValues = values
                .Where(x => x.IsActive)
                .Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.MealId.ToString()
                }).ToList();

            ViewBag.v = mealValues;

            var client2 = _httpClientFactory.CreateClient();
            var responseMessage2 = await client2.GetAsync($"{_apiSettings.BaseUrl}AmenitiesSub");

            var jsonData2 = await responseMessage2.Content.ReadAsStringAsync();
            var values2 = JsonConvert.DeserializeObject<List<ResultAmenitiesSubDto>>(jsonData2);

            List<SelectListItem> amenitiesSubValues = (from x in values2.ToList()
                                               select new SelectListItem
                                               {
                                                   Text = x.AmenitiesSubName,
                                                   Value = x.AmenitiesSubId.ToString()
                                               }).ToList();
            ViewBag.AmenitiesSubList = amenitiesSubValues;

            var model = new CreatePSingleViewModel();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePSingle(CreatePSingleViewModel model, IFormFile VideoFile, IFormFile[] PictureImages)
        {
            if (VideoFile != null)
            {
                // Dosya uzantısını kontrol et
                var videoExtension = Path.GetExtension(VideoFile.FileName).ToLower();
                var allowedExtensions = new[] { ".mp4", ".avi", ".mov" };
                if (!allowedExtensions.Contains(videoExtension))
                {
                    ModelState.AddModelError("VideoFile", "Geçersiz video formatı.");
                    return View(model.CreatePSingleDto);
                }

                // Video dosyasını kaydet
                string newVideoName = Guid.NewGuid().ToString() + videoExtension;
                string videoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "VideoUploads", newVideoName);

                using (var stream = new FileStream(videoPath, FileMode.Create))
                {
                    await VideoFile.CopyToAsync(stream);
                }

                // DTO'ya videonun URL'sini ekleyin
                model.CreatePSingleDto.VideoUrl = "/VideoUploads/" + newVideoName;
            }

            var id = _loginService.GetUserId;
            model.CreatePSingleDto.UserId = int.Parse(id);

            // API'ye JSON gönderme
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(model.CreatePSingleDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");

            // API'ye POST isteği gönder
            var responseMessage = await client.PostAsync($"{_apiSettings.BaseUrl}PropertySingle", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                var responseContent = await responseMessage.Content.ReadAsStringAsync();
                var response = JsonConvert.DeserializeObject<dynamic>(responseContent);
                int newId = response.id;

                if (PictureImages != null && PictureImages.Length > 0)
                {
                    foreach (var picture in PictureImages)
                    {
                        // Dosya uzantısını al
                        string fileExtension = Path.GetExtension(picture.FileName);

                        // Yeni dosya ismi oluştur
                        string newName = Guid.NewGuid().ToString() + fileExtension;

                        // Dosya yolu
                        string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "TitleImage", newName);

                        // Dosya kaydetme işlemi
                        using (var stream = new FileStream(path, FileMode.Create))
                        {
                            // Asenkron kopyalama işlemi için await kullanmalısınız
                            await picture.CopyToAsync(stream);
                        }

                        // Yüklenen resmin URL'sini DTO'ya ekleyin
                        model.CreatePSingleImgDto.Url = "/TitleImage/" + newName;  // URL formatı

                        // PSId alanını güncelle
                        model.CreatePSingleImgDto.PSId = newId;

                        var client2 = _httpClientFactory.CreateClient();
                        var imgJsonData = JsonConvert.SerializeObject(model.CreatePSingleImgDto);
                        StringContent imgStringContent = new StringContent(imgJsonData, Encoding.UTF8, "application/json");
                        await client2.PostAsync($"{_apiSettings.BaseUrl}PSingleImg", imgStringContent);
                    }
                }
                
                return RedirectToAction("Index");
            }

            // API isteği başarısız olursa hata mesajı göster
            ModelState.AddModelError(string.Empty, "API'ye istek gönderirken bir hata oluştu. Lütfen tekrar deneyin.");
            return View(model.CreatePSingleDto);
        }

        public async Task<IActionResult> DeletePSingle(int id)
        {
            var client = _httpClientFactory.CreateClient();

            // Önce, PSId'ye ait resimleri sorgulayıp silmek için API çağrısı yapalım
            var responseImages = await client.GetAsync($"{_apiSettings.BaseUrl}PSingleImg/GetPSingleImgByUser?id={id}");
            if (responseImages.IsSuccessStatusCode)
            {
                var imageContent = await responseImages.Content.ReadAsStringAsync();
                var images = JsonConvert.DeserializeObject<List<ResultPSingleImgDto>>(imageContent);

                // Resimlerin silinmesi
                foreach (var image in images)
                {
                    // Dosya sisteminden resmi sil
                    string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "TitleImage", image.Url.TrimStart('/'));
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }

                    // Veritabanından resmi silmek için API çağrısı yap
                    var deleteImageResponse = await client.DeleteAsync($"{_apiSettings.BaseUrl}PSingleImg/{image.PSImageId}");
                    if (!deleteImageResponse.IsSuccessStatusCode)
                    {
                        ModelState.AddModelError(string.Empty, "Resim silinirken bir hata oluştu.");
                        return RedirectToAction("Index");
                    }
                }
            }

            var responseVideo = await client.GetAsync($"{_apiSettings.BaseUrl}PropertySingle/{id}");
            if (responseVideo.IsSuccessStatusCode)
            {
                var videoContent = await responseVideo.Content.ReadAsStringAsync();
                var propertySingle = JsonConvert.DeserializeObject<ResultPSingleDto>(videoContent);

                // Video URL'sini al
                var videoUrl = propertySingle.VideoUrl;
                // Video dosyasını sil
                if (!string.IsNullOrEmpty(videoUrl))
                {
                    string videoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", videoUrl.TrimStart('/'));
                    if (System.IO.File.Exists(videoPath))
                    {
                        System.IO.File.Delete(videoPath);
                    }
                }
            }

            var responseAmenities = await client.GetAsync($"{_apiSettings.BaseUrl}PSingleAmenities/GetPSingleAmenitiesWithPS?id={id}");
            if (responseImages.IsSuccessStatusCode)
            {
                var amenityContent = await responseAmenities.Content.ReadAsStringAsync();
                var amenities = JsonConvert.DeserializeObject<List<ResultPSingleAmenitiesDto>>(amenityContent);

                foreach (var amenity in amenities)
                {

                    // Veritabanından resmi silmek için API çağrısı yap
                    var deleteAmenityResponse = await client.DeleteAsync($"{_apiSettings.BaseUrl}PSingleAmenities/{amenity.AmenitiesId}");
                    if (!deleteAmenityResponse.IsSuccessStatusCode)
                    {
                        ModelState.AddModelError(string.Empty, "Amenity silinirken bir hata oluştu.");
                        return RedirectToAction("Index");
                    }
                }
            }

            // PropertySingle kaydını sil
            var client2 = _httpClientFactory.CreateClient();
            var responseMessage = await client2.DeleteAsync($"{_apiSettings.BaseUrl}PropertySingle/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            // Silme işlemi başarısız olursa hata mesajı göster
            ModelState.AddModelError(string.Empty, "PropertySingle silinirken bir hata oluştu. Lütfen tekrar deneyin.");
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> UpdatePSingle(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}PropertySingle/{id}");

            if (!responseMessage.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "PropertySingle kaydı bulunamadı.");
                return RedirectToAction("Index");
            }

            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var propertySingle = JsonConvert.DeserializeObject<UpdatePSingleDto>(jsonData);

            var responseImages = await client.GetAsync($"{_apiSettings.BaseUrl}PSingleImg/GetPSingleImgByUser?id={id}");
            var imagesData = await responseImages.Content.ReadAsStringAsync();
            var propertyImages = JsonConvert.DeserializeObject<List<UpdatePSingleImgDto>>(imagesData) ?? new List<UpdatePSingleImgDto>();

            // Meal verilerini almak için
            var responseMeals = await client.GetAsync($"{_apiSettings.BaseUrl}Meals");
            var mealJsonData = await responseMeals.Content.ReadAsStringAsync();
            var meals = JsonConvert.DeserializeObject<List<ResultMealDto>>(mealJsonData) ?? new List<ResultMealDto>();

            var activeMeals = meals.Where(x => x.IsActive).ToList();

            int selectedMealId = propertySingle.MealId;

            if (!activeMeals.Any(x => x.MealId == selectedMealId))
            {
                var selectedMeal = meals.FirstOrDefault(x => x.MealId == selectedMealId);
                if (selectedMeal != null)
                {
                    activeMeals.Add(selectedMeal);
                }
            }

            List<SelectListItem> mealValues = activeMeals.Select(x => new SelectListItem
            {
                Text = x.Name,
                Value = x.MealId.ToString()
            }).ToList();

            // Modeli oluştur ve verileri ekle
            var model = new UpdatePSingleViewModel
            {
                UpdatePSingleDto = propertySingle, // UpdatePSingleDto'yu buraya atıyoruz
                UpdatePSingleImgDtos = propertyImages // null kontrolü ile listeyi atıyoruz
            };

            ViewBag.v = mealValues;
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> UpdatePSingle(UpdatePSingleViewModel updatePSingleViewModel, IFormFile VideoFile, IFormFile[] PictureImages)
        {
            var client = _httpClientFactory.CreateClient();
            if (VideoFile != null)
            {
                // Eski videoyu sil
                if (!string.IsNullOrEmpty(updatePSingleViewModel.UpdatePSingleDto.VideoUrl))
                {
                    var oldVideoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", updatePSingleViewModel.UpdatePSingleDto.VideoUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldVideoPath))
                    {
                        System.IO.File.Delete(oldVideoPath); // Eski videoyu sil
                    }
                }

                // Yeni video dosya adını oluştur
                var videoExtension = Path.GetExtension(VideoFile.FileName);
                string newVideoName = $"{Guid.NewGuid()}{videoExtension}";
                string videoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "VideoUploads", newVideoName);

                // Videoyu sunucuya kaydet
                using (var stream = new FileStream(videoPath, FileMode.Create))
                {
                    await VideoFile.CopyToAsync(stream);
                }

                // DTO'ya videonun URL'sini ekleyin
                updatePSingleViewModel.UpdatePSingleDto.VideoUrl = "/VideoUploads/" + newVideoName;
            }

            if (PictureImages != null && PictureImages.Length > 0)
            {
                // Önce, PSId'ye ait resimleri sorgulayıp silmek için API çağrısı yapalım
                var responseImages = await client.GetAsync($"{_apiSettings.BaseUrl}PSingleImg/GetPSingleImgByUser?id={updatePSingleViewModel.UpdatePSingleDto.PSId}");
                if (responseImages.IsSuccessStatusCode)
                {
                    var imageContent = await responseImages.Content.ReadAsStringAsync();
                    var images = JsonConvert.DeserializeObject<List<ResultPSingleImgDto>>(imageContent);

                    // Resimlerin silinmesi
                    foreach (var image in images)
                    {
                        // Dosya sisteminden resmi sil
                        string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", image.Url.TrimStart('/'));
                        if (System.IO.File.Exists(imagePath))
                        {
                            System.IO.File.Delete(imagePath);
                        }

                        // Veritabanından resmi silmek için API çağrısı yap
                        var deleteImageResponse = await client.DeleteAsync($"{_apiSettings.BaseUrl}PSingleImg/{image.PSImageId}");
                        if (!deleteImageResponse.IsSuccessStatusCode)
                        {
                            ModelState.AddModelError(string.Empty, "Resim silinirken bir hata oluştu.");
                            return RedirectToAction("Index");
                        }
                    }
                }

                foreach (var picture in PictureImages)
                {
                    // Dosya uzantısını al
                    string fileExtension = Path.GetExtension(picture.FileName);

                    // Yeni dosya ismi oluştur
                    string newName = Guid.NewGuid().ToString() + fileExtension;

                    // Dosya yolu
                    string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "TitleImage", newName);

                    // Dosya kaydetme işlemi
                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        // Asenkron kopyalama işlemi için await kullanmalısınız
                        await picture.CopyToAsync(stream);
                    }

                    // Yüklenen resmin URL'sini DTO'ya ekleyin
                    updatePSingleViewModel.CreatePSingleImgDto.Url = "/TitleImage/" + newName;  // URL formatı

                    // PSId alanını güncelle
                    updatePSingleViewModel.CreatePSingleImgDto.PSId = updatePSingleViewModel.UpdatePSingleDto.PSId;

                    var client2 = _httpClientFactory.CreateClient();
                    var imgJsonData = JsonConvert.SerializeObject(updatePSingleViewModel.CreatePSingleImgDto);
                    StringContent imgStringContent = new StringContent(imgJsonData, Encoding.UTF8, "application/json");
                    await client2.PostAsync($"{_apiSettings.BaseUrl}PSingleImg", imgStringContent);
                }
            }

            var id = _loginService.GetUserId;
            updatePSingleViewModel.UpdatePSingleDto.UserId = int.Parse(id);

            // API'ye JSON gönderme
            var jsonData = JsonConvert.SerializeObject(updatePSingleViewModel.UpdatePSingleDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");

            // API'ye PUT isteği gönder
            var responseMessage = await client.PutAsync($"{_apiSettings.BaseUrl}PropertySingle/", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View(updatePSingleViewModel);
        }

        public async Task<IActionResult> IsActiveIsFalse(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}PropertySingle/IsActiveIsFalse/" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", "MyAdverts");
            }
            return View();
        }
        public async Task<IActionResult> IsActiveIsTrue(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}PropertySingle/IsActiveIsTrue/" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", "MyAdverts");
            }
            return View();
        }
    }
}
