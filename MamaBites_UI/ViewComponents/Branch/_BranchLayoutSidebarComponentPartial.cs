using MamaBites_UI.Dtos.OrderDtos;
using MamaBites_UI.Dtos.UserDtos;
using MamaBites_UI.Models;
using MamaBites_UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace MamaBites_UI.ViewComponents.Branch
{
    public class _BranchLayoutSidebarComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly ILoginService _loginService;

        public _BranchLayoutSidebarComponentPartial(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings, ILoginService loginService)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _loginService = loginService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = _loginService.GetUserId;
            var client = _httpClientFactory.CreateClient();

            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Orders/GetOrdersActiveByDistrictId?id={userId}");
            var responseMessage2 = await client.GetAsync($"{_apiSettings.BaseUrl}Orders/GetOrdersWaiterByDistrictId?id={userId}");
            var responseMessage3 = await client.GetAsync($"{_apiSettings.BaseUrl}Users/GetUserWithRoleId/{userId}");

            if (responseMessage.IsSuccessStatusCode && responseMessage2.IsSuccessStatusCode && responseMessage3.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var jsonData2 = await responseMessage2.Content.ReadAsStringAsync();
                var jsonData3 = await responseMessage3.Content.ReadAsStringAsync();

                var activeOrders = JsonConvert.DeserializeObject<List<ResultOrderWithBuyerDealerNameDto>>(jsonData);
                var waiterOrders = JsonConvert.DeserializeObject<List<ResultOrderWithBuyerDealerNameDto>>(jsonData2);
                var user = JsonConvert.DeserializeObject<GetByIdUserWithRoleIdDto>(jsonData3);

                ViewBag.ActiveOrderCount = activeOrders.Count;
                ViewBag.PendingOrderCount = waiterOrders.Count;

                return View(user);
            }

            return View();
        }
    }
}
