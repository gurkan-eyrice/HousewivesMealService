using MamaBites_Api.Dtos.AmenitiesSubDtos;

namespace MamaBites_Api.Dtos.MealDtos
{
    public class ResultMealWithAmenitiesDto
    {
        public int MealId { get; set; }
        public string Url { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public bool IsPopular { get; set; }

        public List<ResultAmenitiesSubDto> AmenitiesSub { get; set; }
    }
}
