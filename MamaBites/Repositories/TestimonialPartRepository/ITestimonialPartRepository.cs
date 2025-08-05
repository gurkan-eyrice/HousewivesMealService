using MamaBites_Api.Dtos.TestimonialPartDtos;

namespace MamaBites_Api.Repositories.TestimonialPartRepository
{
    public interface ITestimonialPartRepository
    {
        Task<List<ResultTestimonialPartDto>> GetAllTestimonialPart();

        Task UpdateTestimonialPart(UpdateTestimonialPartDto testimonialPartDto);

        Task<GetByIdTestimonialPartDto> GetTestimonialPart(int id);
    }
}
