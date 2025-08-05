using Dapper;
using MamaBites_Api.Dtos.DocumentDtos;
using MamaBites_Api.Models.DapperContext;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_Api.Repositories.DocumentsRepository
{
    public class DocumentsRepository : IDocumentsRepository
    {
        private readonly Context _context;

        public DocumentsRepository(Context context)
        {
            _context = context;
        }
        public async Task CreateDocuments(CreateDocumentsDto createDocumentsDto)
        {
            string query = "insert into Documents (DocumentUrl,UserId) values (@documentUrl,@userId)";
            var parameters = new DynamicParameters();
            parameters.Add("@documentUrl", createDocumentsDto.DocumentUrl);
            parameters.Add("@userId", createDocumentsDto.UserId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task DeleteDocuments(int id)
        {
            string query = "Delete From Documents Where DocumentId=@documentId";
            var parameters = new DynamicParameters();
            parameters.Add("documentId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task DeleteDocumentsByUserId(int id)
        {
            string query = "DELETE FROM Documents WHERE UserId = @userId";
            var parameters = new DynamicParameters();
            parameters.Add("userId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<List<ResultDocumentsDto>> GetAllDocuments()
        {
            string query = "Select * From Documents";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultDocumentsDto>(query);
                return values.ToList();
            }
        }

        public async Task<GetByIdDocumentsDto> GetDocuments(int id)
        {
            string query = "Select * From Documents Where DocumentId=@documentId";
            var parameters = new DynamicParameters();
            parameters.Add("@documentId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdDocumentsDto>(query, parameters);
                return values;
            }
        }

        public async Task UpdateDocuments(UpdateDocumentsDto updateDocumentsDto)
        {
            string query = "Update Documents Set DocumentUrl=@documentUrl,UserId=@userId where DocumentId=@documentId";
            var parameters = new DynamicParameters();
            parameters.Add("@documentUrl", updateDocumentsDto.DocumentUrl);
            parameters.Add("@userId", updateDocumentsDto.UserId);
            parameters.Add("@documentId", updateDocumentsDto.DocumentId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<List<ResultDocumentsDto>> GetDocumentsByUserId(int id)
        {
            string query = "Select * From Documents Where UserId=@userId";
            var parameters = new DynamicParameters();
            parameters.Add("@userId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultDocumentsDto>(query, parameters);
                return values.ToList();
            }
        }
    }
}
