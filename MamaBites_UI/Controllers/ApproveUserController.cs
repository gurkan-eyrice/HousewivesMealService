using MailKit.Net.Smtp;
using MailKit.Security;
using MamaBites_UI.Dtos.UserDtos;
using MamaBites_UI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Newtonsoft.Json;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using MamaBites_UI.Dtos.DocumentDtos;

namespace MamaBites_UI.Controllers
{
    [Authorize(Roles = "1")]
    public class ApproveUserController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly EmailSettings _emailSettings;

        public ApproveUserController(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings, IOptions<EmailSettings> emailSettings)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _emailSettings = emailSettings.Value;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync(_apiSettings.BaseUrl + "Users/GetAllUserWaiter");

            if (!responseMessage.IsSuccessStatusCode)
            {
                return View();
            }

            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var users = JsonConvert.DeserializeObject<List<ResultUserWithRoleIdDto>>(jsonData);

            var userWithDocsList = new List<UserWithDocumentsViewModel>();

            foreach (var user in users)
            {
                var docResponse = await client.GetAsync($"{_apiSettings.BaseUrl}Documents/GetDocumentsByUserId/{user.UserId}");

                List<ResultDocumentsDto> documents = new List<ResultDocumentsDto>();
                if (docResponse.IsSuccessStatusCode)
                {
                    var docJson = await docResponse.Content.ReadAsStringAsync();
                    documents = JsonConvert.DeserializeObject<List<ResultDocumentsDto>>(docJson);
                }
                userWithDocsList.Add(new UserWithDocumentsViewModel
                {
                    User = user,
                    Documents = documents
                });
            }
            return View(userWithDocsList);
        }

        [HttpPost]
        public async Task<IActionResult> ProcessAction(int userId, string actionType, string message, string email)
        {
            var mimeMessage = new MimeMessage();
            mimeMessage.From.Add(new MailboxAddress("Gürkan Eyrice", _emailSettings.SmtpUser));
            mimeMessage.To.Add(new MailboxAddress("user", email));
            mimeMessage.Subject = "Hesap Bilgilendirmesi";

            var bodyBuilder = new BodyBuilder
            {
                TextBody = $"{message}"
            };
            mimeMessage.Body = bodyBuilder.ToMessageBody();

            using (var smtpClient = new SmtpClient())
            {
                smtpClient.Timeout = 60000;
                smtpClient.Connect(_emailSettings.SmtpServer, _emailSettings.SmtpPort, SecureSocketOptions.StartTls);
                smtpClient.Authenticate(_emailSettings.SmtpUser, _emailSettings.SmtpPassword);
                await smtpClient.SendAsync(mimeMessage);
                smtpClient.Disconnect(true);
            }

            var client = _httpClientFactory.CreateClient();

            if (actionType == "approve")
            {
                var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Users/ApproveUser/" + userId);
                if (!responseMessage.IsSuccessStatusCode)
                {
                    return BadRequest(responseMessage);
                }
            }
            else if (actionType == "reject")
            {
                var deleteDocumentsResponse = await client.DeleteAsync($"{_apiSettings.BaseUrl}Documents/DeleteDocumentsByUserId/{userId}");
                if (!deleteDocumentsResponse.IsSuccessStatusCode)
                {
                    return BadRequest(deleteDocumentsResponse);
                }
                var responseMessage = await client.DeleteAsync($"{_apiSettings.BaseUrl}Users/{userId}");
                if (!responseMessage.IsSuccessStatusCode)
                {
                    return BadRequest(responseMessage);
                }
            }
            return RedirectToAction("Index");
        }
    }
}