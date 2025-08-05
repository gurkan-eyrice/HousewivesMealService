using MamaBites_UI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace MamaBites_UI.ViewComponents.DashBoard
{
    public class _DashboardStatisticsComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        public _DashboardStatisticsComponentPartial(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();

            #region Aktif Satıcı Sayısı
            var responseMessage1 = await client.GetAsync(_apiSettings.BaseUrl + "Dashboard/ActiveSalerCount");
            var jsonData1 = await responseMessage1.Content.ReadAsStringAsync();
            ViewBag.activeSalerCount = jsonData1;
            #endregion

            #region Aktif Müşteri Sayısı
            var responseMessage2 = await client.GetAsync(_apiSettings.BaseUrl + "Dashboard/ActiveCustomerCount");
            var jsonData2 = await responseMessage2.Content.ReadAsStringAsync();
            ViewBag.activeCustomerCount = jsonData2;
            #endregion

            #region Aktif Şube Sayısı
            var responseMessage3 = await client.GetAsync(_apiSettings.BaseUrl + "Dashboard/ActiveBranchCount");
            var jsonData3 = await responseMessage3.Content.ReadAsStringAsync();
            ViewBag.activeBranchCount = jsonData3;
            #endregion

            #region Toplam Ürün Sayısı
            var responseMessage4 = await client.GetAsync(_apiSettings.BaseUrl + "Dashboard/TotalPSCount");
            var jsonData4 = await responseMessage4.Content.ReadAsStringAsync();
            ViewBag.totalPSCount = jsonData4;
            #endregion

            #region Günlük Satış Sayısı
            var responseMessage5 = await client.GetAsync(_apiSettings.BaseUrl + "Dashboard/TotalOrderCountDaily");
            var jsonData5 = await responseMessage5.Content.ReadAsStringAsync();
            ViewBag.totalOrderCountDaily = jsonData5;
            #endregion

            #region Günlük Ciro
            var responseMessage6 = await client.GetAsync(_apiSettings.BaseUrl + "Dashboard/TotalOrderPriceDaily");
            var jsonData6 = await responseMessage6.Content.ReadAsStringAsync();
            ViewBag.totalOrderPriceDaily = jsonData6;
            #endregion

            #region En Çok Ürüne Sahip Yemek
            var responseMessage7 = await client.GetAsync(_apiSettings.BaseUrl + "Dashboard/BestMealHasPS");
            var jsonData7 = await responseMessage7.Content.ReadAsStringAsync();
            ViewBag.bestMealHasPS = jsonData7;
            #endregion

            #region En Az Ürüne Sahip Yemek
            var responseMessage8 = await client.GetAsync(_apiSettings.BaseUrl + "Dashboard/LeastMealHasPS");
            var jsonData8 = await responseMessage8.Content.ReadAsStringAsync();
            ViewBag.leastMealHasPS = jsonData8;
            #endregion

            #region Bugün En Çok Satılan Yemek
            var responseMessage9 = await client.GetAsync(_apiSettings.BaseUrl + "Dashboard/BestSellingMealToday");
            var jsonData9 = await responseMessage9.Content.ReadAsStringAsync();
            ViewBag.bestSellingMealToday = jsonData9;
            #endregion

            #region Bugün En Az Satılan Yemek
            var responseMessage10 = await client.GetAsync(_apiSettings.BaseUrl + "Dashboard/LeastSellingMealToday");
            var jsonData10 = await responseMessage10.Content.ReadAsStringAsync();
            ViewBag.leastSellingMealToday = jsonData10;
            #endregion

            #region Bugün En Çok Satan Satıcı
            var responseMessage11 = await client.GetAsync(_apiSettings.BaseUrl + "Dashboard/BestSellingDealerToday");
            var jsonData11 = await responseMessage11.Content.ReadAsStringAsync();
            ViewBag.bestSellingDealerToday = jsonData11;
            #endregion

            #region Bugün En Çok Satılan Ürün
            var responseMessage12 = await client.GetAsync(_apiSettings.BaseUrl + "Dashboard/BestSellingPropertySingleToday");
            var jsonData12 = await responseMessage12.Content.ReadAsStringAsync();
            ViewBag.bestSellingPropertySingleToday = jsonData12;
            #endregion

            return View();
        }
    }
}
