using System.ComponentModel.DataAnnotations.Schema;

namespace MamaBites_UI.Dtos.AboutPageWhyUsDtos
{
    public class UpdateAboutPageWhyUsDto
    {
        public int WhyUsId { get; set; }
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public string Description1 { get; set; }
        public string ImgUrl { get; set; }

        [NotMapped]
        public IFormFile PictureImage { get; set; }
    }
}
