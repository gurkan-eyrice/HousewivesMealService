using MamaBites_Api.Dtos.PSingleImgDtos;

namespace MamaBites_Api.Dtos.PSingleDtos
{
    public class GetByIdPSingleWithImagesDto
    {
        public int PSId { get; set; }
        public string Name { get; set; }
        public string Description1 { get; set; }
        public string Description2 { get; set; }
        public decimal Price { get; set; }
        public string VideoUrl { get; set; }
        public string UserName { get; set; }
        public string MealName { get; set; }
        public bool IsActive { get; set; }
        public List<GetByIdPSingleImgDto> Images { get; set; }
    }
}
