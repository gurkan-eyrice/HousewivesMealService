using System.ComponentModel.DataAnnotations;

namespace MamaBites_UI.Models
{
    public class ResetPasswordViewModel
    {
        [Required(ErrorMessage = "Kullanıcı ID zorunludur.")]
        public string UserId { get; set; }

        [Required(ErrorMessage = "Token zorunludur.")]
        public string Token { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Şifre tekrarı zorunludur.")]
        [Compare("Password", ErrorMessage = "Şifreler eşleşmiyor.")]
        public string ConfirmPassword { get; set; }
    }

}
