using MailKit.Net.Smtp;
using MailKit.Security;
using MamaBites_UI.Filters;
using MamaBites_UI.Models;
using MamaBites_UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MimeKit;

namespace MamaBites_UI.Controllers
{
    [RestrictBranchAccess]
    public class ContactController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApiSettings _apiSettings;
        private readonly ILoginService _loginService;
        private readonly EmailSettings _emailSettings;

        public ContactController(IHttpClientFactory httpClientFactory, IOptions<ApiSettings> apiSettings, ILoginService loginService, IOptions<EmailSettings> emailSettings)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
            _loginService = loginService;
            _emailSettings = emailSettings.Value;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SendEmail(string name, string email, string message)
        {
            var mimeMessage = new MimeMessage();

            // Kullanıcının adı ve e-posta adresini 'from' alanına ekliyoruz (kimden geldiğini belirtmek için)
            mimeMessage.From.Add(new MailboxAddress(name, email));

            // Kendi e-posta adresinizi 'to' alanına ekliyoruz (size gönderilen mesaj)
            mimeMessage.To.Add(new MailboxAddress("Gürkan Eyrice", _emailSettings.SmtpUser));

            mimeMessage.Subject = "Message from Contact Form"; // E-posta konusu

            // E-posta içeriği
            var bodyBuilder = new BodyBuilder
            {
                TextBody = $"Name: {name}\nEmail: {email}\nMessage: {message}"
            };

            mimeMessage.Body = bodyBuilder.ToMessageBody(); // E-posta içeriği

            // SMTP üzerinden e-posta gönderimi
            using (var smtpClient = new SmtpClient())
            {
                try
                {
                    smtpClient.Timeout = 60000; // Bağlantı süresi
                    smtpClient.Connect(_emailSettings.SmtpServer, _emailSettings.SmtpPort, SecureSocketOptions.StartTls);
                    smtpClient.Authenticate(_emailSettings.SmtpUser, _emailSettings.SmtpPassword);
                    await smtpClient.SendAsync(mimeMessage);  // Kullanıcının mesajını kendi e-posta adresinizle gönderiyorsunuz
                    smtpClient.Disconnect(true);
                }
                catch (Exception ex)
                {
                    // Hata durumunda loglama veya mesaj gönderme
                    Console.WriteLine(ex.Message);
                    return BadRequest("There was an error sending the email.");
                }
            }

            return RedirectToAction("ThankYou"); // Başarıyla gönderildikten sonra teşekkür sayfasına yönlendirme
        }

        public IActionResult ThankYou()
        {
            return View(); // Kullanıcıya teşekkür sayfası göstermek için
        }
    }
}
