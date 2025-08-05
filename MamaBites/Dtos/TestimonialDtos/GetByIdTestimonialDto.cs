namespace MamaBites_Api.Dtos.TestimonialDtos
{
    public class GetByIdTestimonialDto
    {
        public int TId { get; set; }
        public string Name { get; set; }
        public string Occupation { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }
}
