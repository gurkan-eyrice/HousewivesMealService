namespace MamaBites_UI.Dtos.MealDtos
{
    public class GetByIdMealDto
    {
        public int MealId { get; set; }
        public string Url { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public bool IsPopular { get; set; }
    }
}
