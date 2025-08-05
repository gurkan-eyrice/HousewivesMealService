using System.ComponentModel.DataAnnotations.Schema;

namespace MamaBites_UI.Dtos.MealDtos
{
    public class CreateMealDto
    {
        public string Url { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public bool IsPopular { get; set; }

        [NotMapped]
        public IFormFile PictureImage { get; set; }
    }
}
