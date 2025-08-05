using System.ComponentModel.DataAnnotations.Schema;

namespace MamaBites_UI.Dtos.PSingleDtos
{
    public class CreatePSingleDto
    {
        public string Name { get; set; }
        public string Description1 { get; set; }
        public string Description2 { get; set; }
        public decimal Price { get; set; }
        public string VideoUrl { get; set; }
        public int UserId { get; set; }
        public int MealId { get; set; }
        public bool IsActive { get; set; }

        [NotMapped]
        public IFormFile VideoFile { get; set; }
    }
}
