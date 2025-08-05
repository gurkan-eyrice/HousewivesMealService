using MailKit.Net.Smtp;
using MailKit.Security;
using MamaBites_UI.Dtos.UserDtos;
using MamaBites_UI.Filters;
using MamaBites_UI.Models;
using MamaBites_UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MimeKit;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Text;

namespace MamaBites_UI.Controllers
{
    [RestrictBranchAccess]
    public class SettingsGeneralController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly ILoginService _loginService;
        private readonly EmailSettings _emailSettings;

        public SettingsGeneralController(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings, ILoginService loginService, IOptions<EmailSettings> emailSettings)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _loginService = loginService;
            _emailSettings = emailSettings.Value;
        }
        public async Task<IActionResult> Index()
        {
            var userId = _loginService.GetUserId;
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Users/GetUserWithRoleId/{userId}");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var user = JsonConvert.DeserializeObject<UpdateUserDto>(jsonData);
                HttpContext.Session.SetString("UserEmail", user.Email);
                HttpContext.Session.SetString("UserPhoneNumber", user.PhoneNumber);
                HttpContext.Session.SetString("UserUserName", user.UserName);
                return View(user);
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateUser(UpdateUserDto updateUserDto)
        {
            TempData["UserName"] = updateUserDto.UserName;
            TempData["Email"] = updateUserDto.Email;
            TempData["PhoneNumber"] = updateUserDto.PhoneNumber;
            string sessionEmail = HttpContext.Session.GetString("UserEmail") ?? "";
            string sessionPhoneNumber = HttpContext.Session.GetString("UserPhoneNumber") ?? "";
            string sessionUserName = HttpContext.Session.GetString("UserUserName") ?? "";
            if (updateUserDto.Email != sessionEmail || updateUserDto.PhoneNumber != sessionPhoneNumber || updateUserDto.UserName != sessionUserName)
            {
                var client = _httpClientFactory.CreateClient();
                var responseMessage = await client.GetAsync(_apiSettings.BaseUrl + "Users/GetAllUserWithRoleId");

                List<ResultUserWithRoleIdDto> values = new List<ResultUserWithRoleIdDto>();

                if (responseMessage.IsSuccessStatusCode)
                {
                    var jsonData = await responseMessage.Content.ReadAsStringAsync();
                    values = JsonConvert.DeserializeObject<List<ResultUserWithRoleIdDto>>(jsonData);
                }

                values = values.Where(u => u.UserId != updateUserDto.UserId).ToList();

                bool isUserNameExists = values.Any(u => u.UserName == updateUserDto.UserName);
                bool isEmailExists = values.Any(u => u.Email == updateUserDto.Email);
                bool isPhoneNumberExists = values.Any(u => u.PhoneNumber == updateUserDto.PhoneNumber);

                if (isUserNameExists || isEmailExists || isPhoneNumberExists)
                {
                    var errorMessage = "Aşağıdaki bilgiler zaten sistemde kayıtlı:\n";

                    if (isUserNameExists)
                        errorMessage += "- Kullanıcı adı zaten kullanılıyor.\n";

                    if (isEmailExists)
                        errorMessage += "- E-posta adresi zaten kullanılıyor.\n";

                    if (isPhoneNumberExists)
                        errorMessage += "- Telefon numarası zaten kullanılıyor.\n";

                    return Json(new { success = false, message = errorMessage });
                }
                // Rastgele 6 haneli doğrulama kodu oluşturuluyor
                int confirmCode = RandomNumberGenerator.GetInt32(100000, 1000000);
                TempData["ConfirmationCode"] = confirmCode;
                try
                {
                    var mimeMessage = new MimeMessage();
                    mimeMessage.From.Add(new MailboxAddress("Gürkan Eyrice", _emailSettings.SmtpUser));
                    mimeMessage.To.Add(new MailboxAddress("User", updateUserDto.Email));
                    mimeMessage.Subject = "Email Konfirmasyon Kodu";

                    var bodyBuilder = new BodyBuilder
                    {
                        TextBody = $"Email Adresinizin Konfirmasyon Kodu: {confirmCode}"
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

                    return Json(new { success = true, message = "E-posta gönderildi." });
                }
                catch (Exception ex)
                {
                    // Hata durumunda kullanıcıya mesaj göster
                    return Json(new { success = false, message = "E-posta gönderilirken bir hata oluştu.", error = ex.Message });
                }
            }
            return Json(new { success = false, message = "Bilgileriniz Değiştirilmedi." });
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmCode(string code)
        {
            if(code == TempData["ConfirmationCode"].ToString())
            {
                var userId = _loginService.GetUserId;
                var client = _httpClientFactory.CreateClient();
                var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Users/GetUserWithRoleId/{userId}");
                if (responseMessage.IsSuccessStatusCode)
                {
                    var jsonData = await responseMessage.Content.ReadAsStringAsync();
                    var user = JsonConvert.DeserializeObject<UpdateUserDto>(jsonData);
                    var phoneNumber = TempData["PhoneNumber"].ToString();
                    if (phoneNumber.StartsWith("+90"))
                    {
                        phoneNumber = phoneNumber.Substring(3);  // "+90" ifadesini kes
                    }
                    user.Email = TempData["Email"].ToString();
                    user.PhoneNumber = phoneNumber;
                    user.UserName = TempData["UserName"].ToString();
                    user.ConfirmCode = code;
                    user.UpdatedDate = DateTime.UtcNow;

                    var jsonData2 = JsonConvert.SerializeObject(user);
                    StringContent stringContent = new StringContent(jsonData2, Encoding.UTF8, "application/json");
                    var responseMessage2 = await client.PutAsync($"{_apiSettings.BaseUrl}Users/", stringContent);
                    if (responseMessage2.IsSuccessStatusCode)
                    {

                        return Json(new { success = true, message = "E-posta gönderildi." });
                    }
                    return View(user);
                }
            }
            return View();
        }
    }
}
