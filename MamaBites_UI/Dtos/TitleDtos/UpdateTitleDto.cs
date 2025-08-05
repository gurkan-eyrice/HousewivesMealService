using System.ComponentModel.DataAnnotations.Schema;

namespace MamaBites_UI.Dtos.TitleDtos
{
    public class UpdateTitleDto
    {
        public int TitleId { get; set; }
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public string ImgUrl { get; set; }

        [NotMapped]
        public IFormFile PictureImage { get; set; }
    }
}
