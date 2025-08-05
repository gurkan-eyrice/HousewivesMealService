using System.ComponentModel.DataAnnotations.Schema;

namespace MamaBites_UI.Dtos.WhoWeAreDtos
{
    public class UpdateWhoWeAreDto
    {
        public int WhoWeAreId { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string Description1 { get; set; }
        public string Description2 { get; set; }
        public string ImgUrl { get; set; }

        [NotMapped]
        public IFormFile PictureImage { get; set; }
    }
}
