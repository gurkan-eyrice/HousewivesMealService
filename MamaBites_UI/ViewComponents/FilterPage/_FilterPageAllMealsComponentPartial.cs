using MamaBites_UI.Dtos.PSingleDtos;
using MamaBites_UI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace MamaBites_UI.ViewComponents.FilterPage
{
    public class _FilterPageAllMealsComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;

        public _FilterPageAllMealsComponentPartial(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
        }

        public async Task<IViewComponentResult> InvokeAsync(int id, int page = 1, int pageSize = 15)
        {
            ViewData["MealId"] = id;

            List<ResultPSingleWithUserCityDto> allItems;

            var sessionData = HttpContext.Session.GetString("FilteredResults");

            if (!string.IsNullOrEmpty(sessionData))
            {
                allItems = JsonConvert.DeserializeObject<List<ResultPSingleWithUserCityDto>>(sessionData);
            }
            else
            {
                var client = _httpClientFactory.CreateClient();
                var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}PropertySingle/GetPSingleByUserCityAsync?id={id}");

                if (!responseMessage.IsSuccessStatusCode)
                    return View(new PaginationResult<ResultPSingleWithUserCityDto>());

                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                allItems = JsonConvert.DeserializeObject<List<ResultPSingleWithUserCityDto>>(jsonData);
            }

            // Toplam veri sayısı
            int totalCount = allItems.Count;

            // Veriyi sayfalara böl
            var pagedItems = allItems
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var paginationResult = new PaginationResult<ResultPSingleWithUserCityDto>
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