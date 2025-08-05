using MamaBites_UI.Dtos.ToDoListDtos;
using MamaBites_UI.Models;
using MamaBites_UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;

namespace MamaBites_UI.Controllers
{
    public class DashBoardController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;

        public DashBoardController(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings, ILoginService loginService)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddToDoList(CreateToDoListDto createToDoListDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createToDoListDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync($"{_apiSettings.BaseUrl}ToDoList", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteToDoLists(List<int> selectedIds)
        {
            if (selectedIds == null || !selectedIds.Any())
            {
                // Gerekirse kullanıcıya bilgi ver
                return RedirectToAction("Index");
            }

            var client = _httpClientFactory.CreateClient();

            foreach (var id in selectedIds)
            {
                var response = await client.DeleteAsync($"{_apiSettings.BaseUrl}ToDoList/{id}");
            }

            return RedirectToAction("Index");
        }
    }
}
