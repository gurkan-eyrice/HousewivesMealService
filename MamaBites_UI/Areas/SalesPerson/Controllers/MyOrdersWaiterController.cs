using MamaBites_UI.Dtos.OrderDtos;
using MamaBites_UI.Models;
using MamaBites_UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace MamaBites_UI.Areas.SalesPerson.Controllers
{
    [Authorize(Roles = "2")]
    [Area("SalesPerson")]
    public class MyOrdersWaiterController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly ILoginService _loginService;

        public MyOrdersWaiterController(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings, ILoginService loginService)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _loginService = loginService;
        }
        public async Task<IActionResult> Index()
        {
            var userId = _loginService.GetUserId;
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Orders/GetOrdersNotApprovedByUserId?id={userId}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var orders = JsonConvert.DeserializeObject<List<ResultOrderWithPSingleNameDto>>(jsonData);

                return View(orders);
            }

            return View();
        }

        public async Task<IActionResult> Accept(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Orders/IsAcceptedIsTrue/" + id);
            var responseMessage2 = await client.GetAsync($"{_apiSettings.BaseUrl}Orders/UpdateDateUpdate/" + id);
            if (responseMessage.IsSuccessStatusCode && responseMessage2.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", "MyOrdersWaiter");
            }
            return View();
        }

        public async Task<IActionResult> Reject(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.DeleteAsync($"{_apiSettings.BaseUrl}Orders/" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", "MyOrdersWaiter");
            }
            return View();
        }
    }
}
