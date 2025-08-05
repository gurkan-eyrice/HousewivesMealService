using MamaBites_UI.Dtos.UserDtos;
using MamaBites_UI.Models;
using MamaBites_UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Text;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;
using Microsoft.AspNetCore.Identity;
using MamaBites_UI.Dtos.LocationDtos;
using System.Net.Http;
using MamaBites_UI.Dtos.DocumentDtos;


namespace MamaBites_UI.Controllers
{
    public class RegisterController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly EmailSettings _emailSettings;

        public RegisterController(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings, ILoginService loginService, IOptions<EmailSettings> emailSettings)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _emailSettings = emailSettings.Value;
        }
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}GetLocation");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultCityDto>>(jsonData);
                return View(values);
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserDto createUserDto, List<IFormFile> Documents)
        {
            var client2 = _httpClientFactory.CreateClient();
            var responseMessage2 = await client2.GetAsync(_apiSettings.BaseUrl + "Users/GetAllUserWithRoleId");
            if (responseMessage2.IsSuccessStatusCode)
            {
                var jsonData2 = await responseMessage2.Content.ReadAsStringAsync();
                var users = JsonConvert.DeserializeObject<List<ResultUserWithRoleIdDto>>(jsonData2);

                var existingUserByEmail = users.FirstOrDefault(u => u.Email == createUserDto.Email);
                if (existingUserByEmail != null)
                {
                    if (existingUserByEmail.IsConfirm == false)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Hesabınızın konfirmasyon kodu girilmemiştir. Lütfen 1 dakika içinde tekrar deneyiniz."
                        });
                    }

                    return Json(new
                    {
                        success = false,
                        message = "Bu e-posta adresi zaten kayıtlı."
                    });
                }

                var existingUserByUsername = users.FirstOrDefault(u => u.UserName == createUserDto.UserName);
                if (existingUserByUsername != null)
                {
                    if (existingUserByUsername.IsConfirm == false)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Hesabınızın konfirmasyon kodu girilmemiştir. Lütfen 1 dakika içinde tekrar deneyiniz."
                        });
                    }

                    return Json(new
                    {
                        success = false,
                        message = "Bu kullanıcı adı zaten kayıtlı."
                    });
                }
            }

            int confirmCode = RandomNumberGenerator.GetInt32(100000, 1000000);
            createUserDto.Role = 5;
            createUserDto.IsConfirm = false;
            createUserDto.ConfirmCode = confirmCode.ToString();
            createUserDto.ImgUrl = "null";
            createUserDto.Description = "null";
            createUserDto.PasswordHash = "null";
            try
            {
                var client = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(createUserDto);
                StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var responseMessage = await client.PostAsync($"{_apiSettings.BaseUrl}Users/CreateAndReturnId", stringContent);

                if (!responseMessage.IsSuccessStatusCode)
                {
                    var errorResponse = await responseMessage.Content.ReadAsStringAsync();
                    return BadRequest($"Kullanıcı oluşturulamadı. Sunucu hatası: {errorResponse}");
                }

                var responseContent = await responseMessage.Content.ReadAsStringAsync();
                var responseObj = JsonConvert.DeserializeObject<dynamic>(responseContent);
                int userId = responseObj.userId;
                HttpContext.Session.SetInt32("UserId", userId);

                if (Documents != null && Documents.Any())
                {
                    foreach (var file in Documents)
                    {
                        if (file.Length > 0)
                        {
                            // Dosya uzantısını al
                            var fileExtension = Path.GetExtension(file.FileName);

                            // Yeni dosya ismi oluştur
                            string newName = Guid.NewGuid().ToString() + fileExtension;

                            // Dosya yolu belirle
                            string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Documents", newName);

                            // Dosya kaydetme işlemi
                            using (var stream = new FileStream(path, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }
                            var documentDto = new CreateDocumentsDto
                            {
                                DocumentUrl = "/Documents/" + newName,
                                UserId = userId  // burada ID'yi kullanıyoruz
                            };

                            var jsonDoc = JsonConvert.SerializeObject(documentDto);
                            StringContent contentDoc = new StringContent(jsonDoc, Encoding.UTF8, "application/json");
                            await client.PostAsync($"{_apiSettings.BaseUrl}Documents", contentDoc);
                        }
                    }
                }

                HttpContext.Session.SetString("UserEmail", createUserDto.Email);

                var mimeMessage = new MimeMessage();
                mimeMessage.From.Add(new MailboxAddress("Gürkan Eyrice", _emailSettings.SmtpUser));
                mimeMessage.To.Add(new MailboxAddress("user", createUserDto.Email));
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

                return Json(new { success = true, message = "Kullanıcı oluşturuldu ve e-posta gönderildi." });
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(500, $"Sunucu isteği başarısız oldu: {ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"İç hata oluştu: {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<IActionResult> ResendCode()
        {
            int confirmCode = RandomNumberGenerator.GetInt32(100000, 1000000);
            int? userId = HttpContext.Session.GetInt32("UserId");
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync(_apiSettings.BaseUrl + "Users/UpdateConfirmCode?confirmCode=" + confirmCode + "&userId=" + userId);
            if (responseMessage.IsSuccessStatusCode)
            {
                var mimeMessage = new MimeMessage();
                mimeMessage.From.Add(new MailboxAddress("Gürkan Eyrice", _emailSettings.SmtpUser));
                mimeMessage.To.Add(new MailboxAddress("user", HttpContext.Session.GetString("UserEmail")));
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
                return Json(new { success = true, message = "Konfirmasyon kodu yeniden gönderildi." });
            }
            else
            {
                return Json(new { success = false, message = "Bir hata oluştu." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmCode(string code)
        {
            try
            {
                var email = HttpContext.Session.GetString("UserEmail");
                // API'den kullanıcı listesini al
                var client = _httpClientFactory.CreateClient();
                var responseMessage = await client.GetAsync(_apiSettings.BaseUrl + "Users/GetAllUserWithRoleId");

                if (!responseMessage.IsSuccessStatusCode)
                {
                    return BadRequest("Kullanıcı listesi alınamadı.");
                }

                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var users = JsonConvert.DeserializeObject<List<ResultUserWithRoleIdDto>>(jsonData);

                // Email ve Kod ile kullanıcıyı bul
                var user = users.FirstOrDefault(u => u.Email == email && u.ConfirmCode == code);
                var user2 = users.FirstOrDefault(u => u.Email == email);

                if (user == null)
                {
                    return Json(new { success = false, message = "Konfirmasyon Kodu Hatalı." });
                }

                // Kullanıcıyı doğrula (IsConfirm alanını güncelle)
                user.IsConfirm = true;

                var client2 = _httpClientFactory.CreateClient();
                var jsonData2 = JsonConvert.SerializeObject(user);
                StringContent stringContent = new StringContent(jsonData2, Encoding.UTF8, "application/json");
                // Güncellenen kullanıcıyı API'ye gönder
                var updateResponse = await client.PutAsync($"{_apiSettings.BaseUrl}Users/", stringContent);

                if (user == null)
                {
                    if (user2 != null) // Hata önlemek için null kontrolü
                    {
                        await client.DeleteAsync($"{_apiSettings.BaseUrl}Users/{user2.UserId}");
                    }
                    return BadRequest("Geçersiz doğrulama kodu.");
                }

                // Başarı durumunda yönlendirme
                return RedirectToAction("CreatePassword");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"İç hata oluştu: {ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult CreatePassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreatePassword(string password)
        {
            try
            {
                var email = HttpContext.Session.GetString("UserEmail");
                // API'den kullanıcı listesini al
                var client = _httpClientFactory.CreateClient();
                var responseMessage = await client.GetAsync(_apiSettings.BaseUrl + "Users/GetAllUserWithRoleId");

                if (!responseMessage.IsSuccessStatusCode)
                {
                    return BadRequest("Kullanıcı listesi alınamadı.");
                }

                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var users = JsonConvert.DeserializeObject<List<ResultUserWithRoleIdDto>>(jsonData);

                // Email ve Kod ile kullanıcıyı bul
                var user = users.FirstOrDefault(u => u.Email == email);

                if (user == null)
                {
                    return BadRequest("Geçersiz e-posta veya doğrulama kodu.");
                }

                var passwordHasher = new PasswordHasher<string>(); // veya PasswordHasher<User> sınıfını kullanabilirsiniz
                var hashedPassword = passwordHasher.HashPassword(null, password);

                user.PasswordHash = hashedPassword;

                var client2 = _httpClientFactory.CreateClient();
                var jsonData2 = JsonConvert.SerializeObject(user);
                StringContent stringContent = new StringContent(jsonData2, Encoding.UTF8, "application/json");
                // Güncellenen kullanıcıyı API'ye gönder
                var updateResponse = await client.PutAsync($"{_apiSettings.BaseUrl}Users/", stringContent);

                if (!updateResponse.IsSuccessStatusCode)
                {
                    return BadRequest("Şifre Oluşturma işlemi başarısız.");
                }

                var viewModel = new MessageViewModel { Message = "Şifreniz başarıyla oluşturuldu. Hesabınız değerlendirme sürecine alınmıştır. Başvurunuzun sonucu en geç 1 hafta içerisinde e-posta adresinize iletilecektir." };

                return View("CreatePassword", viewModel);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"İç hata oluştu: {ex.Message}");
            }
        }
    }
}