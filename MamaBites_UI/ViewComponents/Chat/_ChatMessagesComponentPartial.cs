using MamaBites_UI.Dtos.MessageDtos;
using MamaBites_UI.Models;
using MamaBites_UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace MamaBites_UI.ViewComponents.Chat
{
    public class _ChatMessagesComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly ILoginService _loginService;

        public _ChatMessagesComponentPartial(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings, ILoginService loginService)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _loginService = loginService;
        }

        public async Task<IViewComponentResult> InvokeAsync(int senderId)
        {
            var userId = _loginService.GetUserId;
            ViewBag.userId = userId;
            ViewBag.senderId = senderId;

            if (senderId == 0)
            {
                ViewBag.NoMessages = "Lütfen okumak için bir mesaj seçiniz.";
                return View();
            }

            var client = _httpClientFactory.CreateClient();

            // Mesajları çek
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Messages/Chat/{userId}/{senderId}");
            var messages = responseMessage.IsSuccessStatusCode
                ? JsonConvert.DeserializeObject<List<ResultMessageDto>>(await responseMessage.Content.ReadAsStringAsync())
                : new List<ResultMessageDto>();

            // Gönderen kullanıcı bilgilerini çek
            var responseMessage2 = await client.GetAsync($"{_apiSettings.BaseUrl}Messages/user/{senderId}");
            var sender = responseMessage2.IsSuccessStatusCode
                ? JsonConvert.DeserializeObject<GetUserInfosDto>(await responseMessage2.Content.ReadAsStringAsync())
                : null;

            // Alıcı kullanıcı bilgilerini çek
            var responseMessage3 = await client.GetAsync($"{_apiSettings.BaseUrl}Messages/user/{userId}");
            var receiver = responseMessage3.IsSuccessStatusCode
                ? JsonConvert.DeserializeObject<GetUserInfosDto>(await responseMessage3.Content.ReadAsStringAsync())
                : null;

            // ViewBag'e güvenli bir şekilde değer atama
            ViewBag.NameSender = sender?.Name ?? "Bilinmiyor";
            ViewBag.SurNameSender = sender?.Surname ?? "";
            ViewBag.ImgUrlSender = sender?.ImgUrl ?? "/images/default-avatar.png"; // Varsayılan resim

            ViewBag.NameReceiver = receiver?.Name ?? "Bilinmiyor";
            ViewBag.SurNameReceiver = receiver?.Surname ?? "";
            ViewBag.ImgUrlReceiver = receiver?.ImgUrl ?? "/images/default-avatar.png";

            return View(messages);
        }
    }

}
