namespace MamaBites_Api.Dtos.DocumentDtos
{
    public class GetByIdDocumentsDto
    {
        public int DocumentId { get; set; }
        public string DocumentUrl { get; set; }
        public int UserId { get; set; }
    }
}
