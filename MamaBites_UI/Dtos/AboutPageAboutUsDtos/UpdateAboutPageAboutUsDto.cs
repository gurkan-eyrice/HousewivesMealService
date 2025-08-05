using System.ComponentModel.DataAnnotations.Schema;

namespace MamaBites_UI.Dtos.AboutPageAboutUsDtos
{
    public class UpdateAboutPageAboutUsDto
    {
        public int AboutUsId { get; set; }
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public string Description1 { get; set; }
        public string Description2 { get; set; }
        public string ImgUrl { get; set; }
        public string VideoUrl { get; set; }

        [NotMapped]
        public IFormFile PictureImage { get; set; }
        [NotMapped]
        public IFormFile VideoFile { get; set; }
    }
}
