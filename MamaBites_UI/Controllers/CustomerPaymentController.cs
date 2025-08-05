using MamaBites_UI.Dtos.OrderDtos;
using MamaBites_UI.Models;
using MamaBites_UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net.Http;

namespace MamaBites_UI.Controllers
{
    public class CustomerPaymentController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly ILoginService _loginService;

        public CustomerPaymentController(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings, ILoginService loginService)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _loginService = loginService;
        }
        public IActionResult Index(int id)
        {
            ViewBag.OrderId = id;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CompletePayment(int orderId, string cardNumber, string cardName, string expiry, string cvv)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Orders/IsPaymentIsTrue/" + orderId);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("PaymentSuccess", new { orderId = orderId });
            }
            return View();
        }

        public async Task<IActionResult> PaymentSuccess(int orderId)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Orders/{orderId}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var order = JsonConvert.DeserializeObject<GetByIdOrderDto>(jsonData);
                return View(order);
            }
            return View();
        }
    }
}
