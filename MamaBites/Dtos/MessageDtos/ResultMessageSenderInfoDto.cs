namespace MamaBites_Api.Dtos.MessageDtos
{
    public class ResultMessageSenderInfoDto
    {
        public int ReceiverId { get; set; }   
        public int SenderId { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string ImgUrl { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
