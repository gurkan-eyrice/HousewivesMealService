using MamaBites_Api.Dtos.TestimonialDtos;

namespace MamaBites_Api.Repositories.TestimonialRepository
{
    public interface ITestimonialRepository
    {
        Task<List<ResultTestimonialDto>> GetAllTestimonial();
        Task CreateTestimonial(CreateTestimonialDto createTestimonialDto);
        Task DeleteTestimonial(int id);
        Task UpdateTestimonial(UpdateTestimonialDto updateTestimonialDto);
        Task<GetByIdTestimonialDto> GetTestimonial(int id);
        Task IsActiveIsTrue(int id);
        Task IsActiveIsFalse(int id);
    }
}
