using System.ComponentModel.DataAnnotations.Schema;

namespace MamaBites_UI.Dtos.TestimonialPartDtos
{
    public class UpdateTestimonialPartDto
    {
        public int TPId { get; set; }
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public int CustomerNumber { get; set; }
        public string NumberName { get; set; }
        public string ImgUrl { get; set; }

        [NotMapped]
        public IFormFile PictureImage { get; set; }
    }
}
