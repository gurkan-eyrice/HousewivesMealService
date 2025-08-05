using MailKit.Net.Smtp;
using MailKit.Security;
using MamaBites_UI.Dtos.OrderDtos;
using MamaBites_UI.Dtos.PSingleAmenitiesDtos;
using MamaBites_UI.Dtos.PSingleDtos;
using MamaBites_UI.Dtos.PSingleImgDtos;
using MamaBites_UI.Filters;
using MamaBites_UI.Models;
using MamaBites_UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MimeKit;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Text;

namespace MamaBites_UI.Controllers
{
    [RestrictBranchAccess]
    public class PropertySingleController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly ILoginService _loginService;
        private readonly EmailSettings _emailSettings;

        public PropertySingleController(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings, ILoginService loginService, IOptions<EmailSettings> emailSettings)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _loginService = loginService;
            _emailSettings = emailSettings.Value;
        }
        public async Task<IActionResult> Index(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}PropertySingle/GetPSingleWithEmail/{id}");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var product = JsonConvert.DeserializeObject<GetByIdPSingleWithUserEmailDto>(jsonData);
                return View(product);
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> BuyTicket(CreateOrderDto createOrderDto)
        {
            int userId = int.Parse(_loginService.GetUserId);
            createOrderDto.BuyerId = userId;
            createOrderDto.CreatedDate = DateTime.UtcNow;
            createOrderDto.UpdatedDate = DateTime.UtcNow;
            createOrderDto.OrderCode = "temp";
            createOrderDto.IsActive = true;
            createOrderDto.IsAccepted = false;
            createOrderDto.IsDelivered = false;
            createOrderDto.IsPayment = false;
            createOrderDto.IsReceived = false;
            createOrderDto.IsHiddenForSeller = false;
            createOrderDto.IsHiddenForCustomer = false;
            createOrderDto.IsHiddenForBranch = false;

            var client = _httpClientFactory.CreateClient();
            var responseMessage2 = await client.GetAsync($"{_apiSettings.BaseUrl}Orders/GetOrdersNotApprovedByCustomerId?id={userId}");
            if (responseMessage2.IsSuccessStatusCode)
            {
                var jsonData2 = await responseMessage2.Content.ReadAsStringAsync();
                var orders = JsonConvert.DeserializeObject<List<ResultOrderWithDealerNameDto>>(jsonData2);
                if (orders != null && orders.Any())
                {
                    var now = DateTime.UtcNow;
                    var recentOrder = orders.FirstOrDefault(order => order.DealerId == createOrderDto.DealerId && (now - order.CreatedDate).TotalMinutes < 3
                    );

                    if (recentOrder != null)
                    {
                        TempData["ErrorMessage"] = "Satıcıya zaten sipariş verdiniz.3 dakika içinde satıcının siparişinizi yanıtlamasını bekleyiniz.";
                        return RedirectToAction("Index", new { id = createOrderDto.PSingleId });
                    }
                }
            }
            
            var jsonData = JsonConvert.SerializeObject(createOrderDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync($"{_apiSettings.BaseUrl}Orders", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Siparişiniz alınmıştır.Lütfen satıcının cevaplamasını bekleyiniz.";
                return RedirectToAction("Index", new { id = createOrderDto.PSingleId });
            }
            var errorContent = await responseMessage.Content.ReadAsStringAsync();
            Debug.WriteLine(errorContent);
            TempData["ErrorMessage"] = "Bir hata oluştu. Lütfen tekrar deneyiniz.";
            return RedirectToAction("Index", new { id = createOrderDto.PSingleId });
        }

        public async Task<IActionResult> DeletePropertySingle(int id, string message, string email)
        {
            var mimeMessage = new MimeMessage();
            mimeMessage.From.Add(new MailboxAddress("Gürkan Eyrice", _emailSettings.SmtpUser));
            mimeMessage.To.Add(new MailboxAddress("user", email));
            mimeMessage.Subject = "Yemek Bilgilendirmesi";

            var bodyBuilder = new BodyBuilder
            {
                TextBody = $"{message}"
            };
            mimeMessage.Body = bodyBuilder.ToMessageBody();

            using (var smtpClient = new SmtpClient())
            {
                smtpClient.Timeout = 60000;
                smtpClient.Connect(_emailSettings.SmtpServer, _emailSettings.SmtpPort, SecureSocketOptions.StartTls);
                smtpClient.Authenticate(_emailSettings.SmtpUser, _emailSettings.SmtpPassword);
                await smtpClient.SendAsync(mimeMessage);
                smtpClient.Disconnect(true);
            }

            var client = _httpClientFactory.CreateClient();

            ResultPSingleDto propertySingle = null;

            var responseImages = await client.GetAsync($"{_apiSettings.BaseUrl}PSingleImg/GetPSingleImgByUser?id={id}");
            if (responseImages.IsSuccessStatusCode)
            {
                var imageContent = await responseImages.Content.ReadAsStringAsync();
                var images = JsonConvert.DeserializeObject<List<ResultPSingleImgDto>>(imageContent);

                foreach (var image in images)
                {
                    string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "TitleImage", image.Url.TrimStart('/'));
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }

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
                propertySingle = JsonConvert.DeserializeObject<ResultPSingleDto>(videoContent);

                var videoUrl = propertySingle.VideoUrl;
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
                    var deleteAmenityResponse = await client.DeleteAsync($"{_apiSettings.BaseUrl}PSingleAmenities/{amenity.AmenitiesId}");
                    if (!deleteAmenityResponse.IsSuccessStatusCode)
                    {
                        ModelState.AddModelError(string.Empty, "Amenity silinirken bir hata oluştu.");
                        return RedirectToAction("Index");
                    }
                }
            }

            var client2 = _httpClientFactory.CreateClient();
            var responseMessage = await client2.DeleteAsync($"{_apiSettings.BaseUrl}PropertySingle/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", "Filter", new { id = propertySingle.MealId });
            }

            ModelState.AddModelError(string.Empty, "PropertySingle silinirken bir hata oluştu. Lütfen tekrar deneyin.");
            return RedirectToAction("Index");
        }
    }
}
