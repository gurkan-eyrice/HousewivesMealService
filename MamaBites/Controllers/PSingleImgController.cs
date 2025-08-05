using MamaBites_Api.Dtos.PSingleImgDtos;
using MamaBites_Api.Repositories.PSingleImgRepository;
using MamaBites_Api.Repositories.PSingleRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PSingleImgController : ControllerBase
    {
        private readonly IPSingleImgRepository _pSingleImgRepository;

        public PSingleImgController(IPSingleImgRepository pSingleImgRepository)
        {
            _pSingleImgRepository = pSingleImgRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetPSingleImgList()
        {
            var value = await _pSingleImgRepository.GetAllPSingleImg();
            return Ok(value);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePSingleImg(CreatePSingleImgDto createPSingleImgDto)
        {
            await _pSingleImgRepository.CreatePSingleImg(createPSingleImgDto);
            return Ok("PSingleImg Kısmı Başarılı Bir Şekilde Eklendi");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePSingleImg(int id)
        {
            await _pSingleImgRepository.DeletePSingleImg(id);
            return Ok("PSingleImg Kısmı Başarılı Bir Şekilde Silindi");
        }
        [HttpPut]
        public async Task<IActionResult> UpdatePSingleImg(UpdatePSingleImgDto updatePSingleImgDto)
        {
            await _pSingleImgRepository.UpdatePSingleImg(updatePSingleImgDto);
            return Ok("PSingleImg Kısmı Başarıyla Güncellendi");
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPSingleImg(int id)
        {
            var value = await _pSingleImgRepository.GetPSingleImg(id);
            return Ok(value);
        }

        [HttpGet("GetPSingleImgByUser")]
        public async Task<IActionResult> GetPSingleImgByUser(int id)
        {
            var values = await _pSingleImgRepository.GetPSingleImgByUser(id);
            return Ok(values);
        }
    }
}
