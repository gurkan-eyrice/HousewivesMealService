using MamaBites_UI.Dtos.OrderDtos;
using MamaBites_UI.Models;
using MamaBites_UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace MamaBites_UI.ViewComponents.Cart
{
    public class _CartLayoutSidebarComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly ILoginService _loginService;

        public _CartLayoutSidebarComponentPartial(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings, ILoginService loginService)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _loginService = loginService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = _loginService.GetUserId;
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Orders/GetOrdersActiveByCustomerId?id={userId}");
            var responseMessage2 = await client.GetAsync($"{_apiSettings.BaseUrl}Orders/GetOrdersNotApprovedByCustomerId?id={userId}");
            var responseMessage3 = await client.GetAsync($"{_apiSettings.BaseUrl}Orders/GetOrdersPaymentWaiterByCustomerId?id={userId}");
            if (responseMessage.IsSuccessStatusCode && responseMessage2.IsSuccessStatusCode && responseMessage3.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var jsonData2 = await responseMessage2.Content.ReadAsStringAsync();
                var jsonData3 = await responseMessage3.Content.ReadAsStringAsync();
                var ordersActive = JsonConvert.DeserializeObject<List<ResultOrderWithDealerNameDto>>(jsonData);
                var ordersWaiter = JsonConvert.DeserializeObject<List<ResultOrderWithDealerNameDto>>(jsonData2);
                var ordersPaymentWaiter = JsonConvert.DeserializeObject<List<ResultOrderWithDealerNameDto>>(jsonData3);

                ViewBag.ActiveOrderCount = ordersActive.Count;
                ViewBag.PendingOrderCount = ordersWaiter.Count;
                ViewBag.PaymentWaiterCount = ordersPaymentWaiter.Count;
            }
            return View();
        }
    }
}
