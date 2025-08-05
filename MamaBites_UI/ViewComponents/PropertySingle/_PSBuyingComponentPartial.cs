using MamaBites_UI.Dtos.PSingleDtos;
using MamaBites_UI.Dtos.UserDtos;
using MamaBites_UI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace MamaBites_UI.ViewComponents.PropertySingle
{
    public class _PSBuyingComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;

        public _PSBuyingComponentPartial(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
        }
        public async Task<IViewComponentResult> InvokeAsync(int id)
        {
            var client = _httpClientFactory.CreateClient();

            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}PropertySingle/GetPSingleWithUserCity/{id}");
            var responseMessage2 = await client.GetAsync($"{_apiSettings.BaseUrl}Users/GetAllBranch");

            if (responseMessage.IsSuccessStatusCode && responseMessage2.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var jsonData2 = await responseMessage2.Content.ReadAsStringAsync();

                var values = JsonConvert.DeserializeObject<GetByIdPSingleWithUserCityDto>(jsonData);
                var branches = JsonConvert.DeserializeObject<List<ResultUserDto>>(jsonData2);

                var filteredBranches = branches
                    .Where(b => b.City == values.City)
                    .ToList();

                var viewModel = new PSBuyingViewModel
                {
                    PropertySingle = values,
                    Branches = filteredBranches
                };
                return View(viewModel);
            }
            return View();
        }
    }
}
