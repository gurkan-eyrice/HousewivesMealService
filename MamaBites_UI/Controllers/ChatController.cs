using MamaBites_UI.Dtos.MessageDtos;
using MamaBites_UI.Filters;
using MamaBites_UI.Models;
using MamaBites_UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;

namespace MamaBites_UI.Controllers
{
    [Authorize]
    [RestrictBranchAccess]
    public class ChatController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;

        public ChatController(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings, ILoginService loginService)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
        }
        public IActionResult Index(int senderId)
        {
            // senderId'yi ViewComponent'e ViewData ile gönderebilirsiniz
            ViewData["SenderId"] = senderId;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(CreateMessageDto createMessageDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createMessageDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");

            var responseMessage = await client.PostAsync($"{_apiSettings.BaseUrl}Messages", stringContent);

            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", new { senderId = createMessageDto.ReceiverId });
            }

            // Eğer mesaj gönderimi başarısız olursa
            TempData["ErrorMessage"] = "Message could not be sent. Please try again.";
            return View();
        }

        public async Task<IActionResult> DeleteMessage(int id, int senderId)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.DeleteAsync($"{_apiSettings.BaseUrl}Messages/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", new { senderId = senderId });
            }
            return View();
        }
    }

}