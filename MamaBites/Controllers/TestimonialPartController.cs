using MamaBites_Api.Dtos.TestimonialPartDtos;
using MamaBites_Api.Repositories.TestimonialPartRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestimonialPartController : ControllerBase
    {
        private readonly ITestimonialPartRepository _testimonialPartRepository;

        public TestimonialPartController(ITestimonialPartRepository testimonialPartRepository)
        {
            _testimonialPartRepository = testimonialPartRepository;
        }

        [HttpGet]
        public async Task<IActionResult> TestimonialPartList()
        {
            var values = await _testimonialPartRepository.GetAllTestimonialPart();
            return Ok(values);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateTestimonialPart(UpdateTestimonialPartDto updateTestimonialPartDto)
        {
            await _testimonialPartRepository.UpdateTestimonialPart(updateTestimonialPartDto);
            return Ok("Müşteri Kısmı Başarıyla Güncellendi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTestimonialPart(int id)
        {
            var value = await _testimonialPartRepository.GetTestimonialPart(id);
            return Ok(value);
        }
    }
}
