using MamaBites_Api.Dtos.DocumentDtos;

namespace MamaBites_Api.Repositories.DocumentsRepository
{
    public interface IDocumentsRepository
    {
        Task<List<ResultDocumentsDto>> GetAllDocuments();
        Task<List<ResultDocumentsDto>> GetDocumentsByUserId(int id);
        Task CreateDocuments(CreateDocumentsDto createDocumentsDto);
        Task DeleteDocuments(int id);
        Task DeleteDocumentsByUserId(int id);
        Task UpdateDocuments(UpdateDocumentsDto updateDocumentsDto);
        Task<GetByIdDocumentsDto> GetDocuments(int id);
    }
}
