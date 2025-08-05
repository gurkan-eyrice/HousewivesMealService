using MailKit.Net.Smtp;
using MailKit.Security;
using MamaBites_UI.Dtos.LoginDtos;
using MamaBites_UI.Dtos.UserDtos;
using MamaBites_UI.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using MimeKit;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace MamaBites_UI.Controllers
{
    public class LoginController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly EmailSettings _emailSettings;

        public LoginController(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings, IOptions<EmailSettings> emailSettings)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _emailSettings = emailSettings.Value;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(LoginRequestDTO loginRequestDTO)
        {
            var client = _httpClientFactory.CreateClient();
            var content = new StringContent(System.Text.Json.JsonSerializer.Serialize(loginRequestDTO), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://localhost:7103/api/Login", content);
            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var tokenModel = System.Text.Json.JsonSerializer.Deserialize<JwtResponseModel>(jsonData, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                if (tokenModel?.Token != null)
                {
                    try
                    {
                        JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
                        var token = handler.ReadJwtToken(tokenModel.Token);
                        var claims = token.Claims.ToList();

                        // ✅ exp claim'ini güvenli şekilde DateTime'a çevirme
                        var expClaim = claims.FirstOrDefault(c => c.Type == "exp")?.Value;
                        DateTime? expireDate = null;
                        if (!string.IsNullOrEmpty(expClaim) && long.TryParse(expClaim, out long expSeconds))
                        {
                            expireDate = DateTimeOffset.FromUnixTimeSeconds(expSeconds).UtcDateTime;
                        }

                        var roleClaim = claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

                        claims.Add(new Claim("mamabitestoken", tokenModel.Token));
                        var claimsIdentity = new ClaimsIdentity(claims, JwtBearerDefaults.AuthenticationScheme);

                        var authProps = new AuthenticationProperties
                        {
                            ExpiresUtc = expireDate ?? tokenModel.ExpireDate, // Eğer exp claim'den alındıysa onu kullan, yoksa API'den geleni kullan.
                            IsPersistent = true
                        };

                        await HttpContext.SignInAsync(JwtBearerDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProps);
                        if (roleClaim == "1")
                        {
                            return RedirectToAction("Index", "DashBoard");
                        }
                        if (roleClaim == "2")
                        {
                            return RedirectToAction("Index", "MyAdverts", new { area = "SalesPerson" });
                        }
                        if (roleClaim == "4")
                        {
                            return RedirectToAction("Index", "BranchActiveOrders");
                        }
                        return RedirectToAction("Index", "Default");
                    }
                    catch (Exception ex)
                    {
                        // Hata durumunda, token çözümleme işlemi başarısız olursa
                        ModelState.AddModelError("", $"Token parsing failed: {ex.Message}");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Invalid token received.");
                }
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                try
                {
                    var errorObj = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(errorContent);
                    if (errorObj != null && errorObj.ContainsKey("message"))
                    {
                        ModelState.AddModelError("", errorObj["message"]); // API'den gelen mesajı göster
                    }
                    else
                    {
                        ModelState.AddModelError("", "Giriş başarısız.");
                    }
                }
                catch
                {
                    ModelState.AddModelError("", "Sunucudan hata mesajı alınamadı.");
                }
            }
            return View();
        }

        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return BadRequest(new { success = false, message = "Geçersiz e-posta adresi." });
            }

            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync(_apiSettings.BaseUrl + "Users/GetAllUserWithRoleId");
            List<ResultUserWithRoleIdDto> values = new List<ResultUserWithRoleIdDto>();

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                values = JsonConvert.DeserializeObject<List<ResultUserWithRoleIdDto>>(jsonData);
            }

            var user = values.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

            if (user == null)
            {
                return NotFound(new { success = false, message = "Bu e-posta adresiyle kayıtlı kullanıcı bulunamadı." });
            }

            var passwordResetToken = GeneratePasswordResetToken();
            var resetLink = Url.Action("ResetPassword", "Login", new
            {
                userId = user.UserId,
                token = passwordResetToken
            }, HttpContext.Request.Scheme);

            try
            {
                var requestUrl = $"{_apiSettings.BaseUrl}Users/SavePasswordResetTokenToDatabase?userId={user.UserId}&token={passwordResetToken}";
                // PUT isteğini gönder
                var responseMessage2 = await client.PutAsync(requestUrl, null);

                var mimeMessage = new MimeMessage();
                mimeMessage.From.Add(new MailboxAddress("Gürkan Eyrice", _emailSettings.SmtpUser));
                mimeMessage.To.Add(new MailboxAddress("User", email));
                mimeMessage.Subject = "Şifre Sıfırlama Talebi";

                var bodyBuilder = new BodyBuilder
                {
                    TextBody = $"Merhaba, şifrenizi sıfırlamak için aşağıdaki linki tıklayınız:\n{resetLink}"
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

                return Ok(new { success = true, message = "E-posta adresinize şifre sıfırlama bağlantısı gönderildi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "E-posta gönderme sırasında hata oluştu.", error = ex.Message });
            }
        }

        public string GeneratePasswordResetToken()
        {
            return Guid.NewGuid().ToString();
        }

        [HttpGet]
        public async Task<IActionResult> ResetPassword(string userId, string token)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
            {
                return BadRequest("Geçersiz istek.");
            }

            // Kullanıcıyı veritabanından al
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Users/GetUserWithRoleId/{userId}");

            if (!responseMessage.IsSuccessStatusCode)
            {
                return NotFound("Kullanıcı bulunamadı.");
            }

            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var user = JsonConvert.DeserializeObject<ResultUserWithRoleIdDto>(jsonData);

            // Token eşleşiyor mu?
            if (user.ResetToken != token || user.ResetTokenExpiration < DateTime.UtcNow)
            {
                return BadRequest("Şifre sıfırlama token'inin süresi dolmuş veya geçersiz.");
            }

            // Kullanıcı bilgilerini View'a gönder
            ViewBag.UserId = userId;
            ViewBag.Token = token;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel resetPasswordViewModel)
        {
            if (string.IsNullOrEmpty(resetPasswordViewModel.UserId) || string.IsNullOrEmpty(resetPasswordViewModel.Token))
            {
                return BadRequest("Geçersiz istek.");
            }

            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"{_apiSettings.BaseUrl}Users/GetUserWithRoleId/{resetPasswordViewModel.UserId}");

            if (!responseMessage.IsSuccessStatusCode)
            {
                return NotFound("Kullanıcı bulunamadı.");
            }

            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var user = JsonConvert.DeserializeObject<ResultUserWithRoleIdDto>(jsonData);

            // Token doğrulaması
            if (user.ResetToken != resetPasswordViewModel.Token || user.ResetTokenExpiration < DateTime.UtcNow)
            {
                return BadRequest("Şifre sıfırlama token'inin süresi dolmuş veya geçersiz.");
            }

            // Şifreyi hash'le
            var passwordHasher = new PasswordHasher<object>();
            user.PasswordHash = passwordHasher.HashPassword(null, resetPasswordViewModel.Password);
            user.UpdatedDate = DateTime.UtcNow;

            // Token'i sıfırla
            user.ResetToken = "InvalidToken";
            user.ResetTokenExpiration = new DateTime(1753, 1, 1);

            var jsonData2 = JsonConvert.SerializeObject(user);
            StringContent stringContent = new StringContent(jsonData2, Encoding.UTF8, "application/json");
            var responseMessage2 = await client.PutAsync($"{_apiSettings.BaseUrl}Users/UpdateUserWithToken", stringContent);
            var responseContent = await responseMessage2.Content.ReadAsStringAsync();
            Console.WriteLine(responseContent);  // API'den gelen hata mesajını log'layın

            if (responseMessage2.IsSuccessStatusCode)
            {
                return Json(new { success = true, message = "Şifre başarıyla değiştirildi." });
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // Kullanıcıyı oturumdan çıkart
            await HttpContext.SignOutAsync(JwtBearerDefaults.AuthenticationScheme);

            // Çıkış yaptıktan sonra yönlendirme işlemi
            return RedirectToAction("Index", "Login"); // Ana sayfaya yönlendir
        }
    }
}
