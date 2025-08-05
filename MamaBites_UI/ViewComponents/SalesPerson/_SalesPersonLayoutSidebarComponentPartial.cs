using MamaBites_UI.Dtos.OrderDtos;
using MamaBites_UI.Dtos.UserDtos;
using MamaBites_UI.Models;
using MamaBites_UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace MamaBites_UI.ViewComponents.SalesPerson
{
    public class _SalesPersonLayoutSidebarComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly ILoginService _loginService;

        public _SalesPersonLayoutSidebarComponentPartial(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings, ILoginService loginService)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _loginService = loginService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = _loginService.GetUserId;
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Users/GetUserWithRoleId/{userId}");
            var responseMessage2 = await client.GetAsync($"{_apiSettings.BaseUrl}Orders/GetOrdersNotApprovedByUserId?id={userId}");
            var responseMessage3 = await client.GetAsync($"{_apiSettings.BaseUrl}Orders/GetOrdersActiveByUserId?id={userId}");
            var responseMessage4 = await client.GetAsync($"{_apiSettings.BaseUrl}Orders/GetOrdersPaymentWaiterByUserId?id={userId}");
            if (responseMessage.IsSuccessStatusCode && responseMessage2.IsSuccessStatusCode && responseMessage3.IsSuccessStatusCode && responseMessage4.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var jsonData2 = await responseMessage2.Content.ReadAsStringAsync();
                var jsonData3 = await responseMessage3.Content.ReadAsStringAsync();
                var jsonData4 = await responseMessage4.Content.ReadAsStringAsync();
                var user = JsonConvert.DeserializeObject<GetByIdUserWithRoleIdDto>(jsonData);
                var ordersWaiter = JsonConvert.DeserializeObject<List<ResultOrderWithPSingleNameDto>>(jsonData2);
                var ordersActive = JsonConvert.DeserializeObject<List<ResultOrderWithPSingleNameDto>>(jsonData3);
                var ordersPaymentWaiter = JsonConvert.DeserializeObject<List<ResultOrderWithPSingleNameDto>>(jsonData4);

                if (string.IsNullOrEmpty(user.ImgUrl) || user.ImgUrl.ToLower() == "null")
                {
                    user.ImgUrl = "~/starter/images/1.jpg";
                }

                ViewBag.PendingOrderCount = ordersWaiter.Count;
                ViewBag.ActiveOrderCount = ordersActive.Count;
                ViewBag.PaymentWaiterCount = ordersPaymentWaiter.Count;

                return View(user);
            }
            return View();
        }
    }
}
