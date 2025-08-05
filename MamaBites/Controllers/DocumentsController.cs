using MamaBites_Api.Dtos.DocumentDtos;
using MamaBites_Api.Repositories.DocumentsRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentsController : ControllerBase
    {
        private readonly IDocumentsRepository _documentsRepository;

        public DocumentsController(IDocumentsRepository documentsRepository)
        {
            _documentsRepository = documentsRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetDocumentsList()
        {
            var value = await _documentsRepository.GetAllDocuments();
            return Ok(value);
        }

        [HttpGet("GetDocumentsByUserId/{id}")]
        public async Task<IActionResult> GetDocumentsByUserId(int id)
        {
            var value = await _documentsRepository.GetDocumentsByUserId(id);
            return Ok(value);
        }

        [HttpPost]
        public async Task<IActionResult> CreateDocuments(CreateDocumentsDto createDocumentsDto)
        {
            await _documentsRepository.CreateDocuments(createDocumentsDto);
            return Ok("Documents Kısmı Başarılı Bir Şekilde Eklendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDocuments(int id)
        {
            await _documentsRepository.DeleteDocuments(id);
            return Ok("Documents Kısmı Başarılı Bir Şekilde Silindi");
        }

        [HttpDelete("DeleteDocumentsByUserId/{id}")]
        public async Task<IActionResult> DeleteDocumentsByUserId(int id)
        {
            await _documentsRepository.DeleteDocumentsByUserId(id);
            return Ok("Documents Kısmı Başarılı Bir Şekilde Silindi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateDocuments(UpdateDocumentsDto updateDocumentsDto)
        {
            await _documentsRepository.UpdateDocuments(updateDocumentsDto);
            return Ok("Documents Kısmı Başarıyla Güncellendi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDocuments(int id)
        {
            var value = await _documentsRepository.GetDocuments(id);
            return Ok(value);
        }
    }
}
