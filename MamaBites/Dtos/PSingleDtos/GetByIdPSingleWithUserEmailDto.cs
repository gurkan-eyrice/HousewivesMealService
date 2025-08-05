namespace MamaBites_Api.Dtos.PSingleDtos
{
    public class GetByIdPSingleWithUserEmailDto
    {
        public int PSId { get; set; }
        public string Name { get; set; }
        public string Description1 { get; set; }
        public string Description2 { get; set; }
        public decimal Price { get; set; }
        public string VideoUrl { get; set; }
        public int UserId { get; set; }
        public string Email { get; set; }
        public int MealId { get; set; }
        public bool IsActive { get; set; }
    }
}
