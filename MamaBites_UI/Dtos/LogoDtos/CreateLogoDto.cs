using System.ComponentModel.DataAnnotations.Schema;

namespace MamaBites_UI.Dtos.LogoDtos
{
    public class CreateLogoDto
    {
        public string Url { get; set; }
        public bool IsActive { get; set; }

        [NotMapped]
        public IFormFile PictureImage { get; set; }
    }
}
