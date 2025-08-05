using MamaBites_Api.Dtos.MessageDtos;

namespace MamaBites_Api.Repositories.MessageRepository
{
    public interface IMessageRepository
    {
        Task<List<ResultMessageDto>> GetInboxMessages(int receiverId); // Kullanıcının aldığı mesajları getir
        Task<List<ResultMessageDto>> GetSentMessages(int senderId); // Kullanıcının gönderdiği mesajları getir
        Task<GetByIdMessageDto> GetMessage(int id); // Belirli bir mesajı getir
        Task CreateMessage(CreateMessageDto createMessageDto); // Mesaj oluştur
        Task DeleteMessage(int id); // Mesaj sil
        Task MarkAsRead(int id); // Mesajı okundu olarak işaretle
        Task<List<ResultMessageDto>> GetChatMessages(int senderId, int receiverId);
        Task<List<ResultMessageSenderInfoDto>> GetSendersInforms(int receiverId);
        Task<GetUserInfosDto> GetUserInfo(int id); // Belirli bir mesajı getir
    }
}
