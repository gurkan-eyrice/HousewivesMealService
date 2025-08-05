using MamaBites_UI.Dtos.OrderDtos;
using MamaBites_UI.Filters;
using MamaBites_UI.Models;
using MamaBites_UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace MamaBites_UI.Controllers
{
    [Authorize(Roles = "3")]
    public class CustomerPastOrdersController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly ILoginService _loginService;

        public CustomerPastOrdersController(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings, ILoginService loginService)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _loginService = loginService;
        }
        public async Task<IActionResult> Index()
        {
            var userId = _loginService.GetUserId;
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Orders/GetOrdersReceivedByCustomerId?id={userId}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var orders = JsonConvert.DeserializeObject<List<ResultOrderWithDealerNameDto>>(jsonData);

                return View(orders);
            }
            return View();
        }

        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Orders/IsHiddenForCustomerIsTrue/" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAll(List<int> orderIds)
        {
            if (orderIds == null || !orderIds.Any())
            {
                return RedirectToAction("Index");
            }

            var client = _httpClientFactory.CreateClient();

            foreach (var orderId in orderIds)
            {
                var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Orders/IsHiddenForCustomerIsTrue/" + orderId);
            }

            return RedirectToAction("Index");
        }
    }
}
