using System.ComponentModel.DataAnnotations.Schema;

namespace MamaBites_UI.Dtos.LogoDtos
{
    public class UpdateLogoDto
    {
        public int LogoId { get; set; }
        public string Url { get; set; }
        public bool IsActive { get; set; }

        [NotMapped]
        public IFormFile PictureImage { get; set; }
    }
}
