using MamaBites_UI.Dtos.PSingleDtos;
using MamaBites_UI.Models;
using MamaBites_UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace MamaBites_UI.ViewComponents.UserPage
{
    public class _UserPageAdsComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;

        public _UserPageAdsComponentPartial(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
        }
        public async Task<IViewComponentResult> InvokeAsync(int id, int page = 1, int pageSize = 15)
        {
            ViewData["UserId"] = id;
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}PropertySingle/GetPSingleWithImagesAsync?id={id}");

            if (!responseMessage.IsSuccessStatusCode)
                return View(new PaginationResult<ResultPSingleWithImagesDto>());

            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<ResultPSingleWithImagesDto>>(jsonData);

            // Toplam veri sayısı
            int totalCount = values.Count;

            // Veriyi sayfalara böl
            var pagedItems = values
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var paginationResult = new PaginationResult<ResultPSingleWithImagesDto>
            {
                Items = pagedItems,
                TotalCount = totalCount,
                PageSize = pageSize,
                CurrentPage = page
            };

            return View(paginationResult);
        }
    }
}
