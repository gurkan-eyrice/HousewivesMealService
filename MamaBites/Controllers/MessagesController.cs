using MamaBites_Api.Dtos.MessageDtos;
using MamaBites_Api.Repositories.LogoRepository;
using MamaBites_Api.Repositories.MessageRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessagesController : ControllerBase
    {
        private readonly IMessageRepository _messageRepository;

        public MessagesController(IMessageRepository messageRepository)
        {
            _messageRepository = messageRepository;
        }

        // 1️ Kullanıcının gelen kutusundaki mesajları getir
        [HttpGet("inbox/{receiverId}")]
        public async Task<IActionResult> GetInboxMessages(int receiverId)
        {
            var messages = await _messageRepository.GetInboxMessages(receiverId);
            if (messages == null || !messages.Any())
            {
                return NotFound("No messages found.");
            }
            return Ok(messages);
        }

        // 2️ Kullanıcının gönderdiği mesajları getir
        [HttpGet("sent/{senderId}")]
        public async Task<IActionResult> GetSentMessages(int senderId)
        {
            var messages = await _messageRepository.GetSentMessages(senderId);
            if (messages == null || !messages.Any())
            {
                return NotFound("No sent messages found.");
            }
            return Ok(messages);
        }

        // 3️ Belirli bir mesajı getir
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMessage(int id)
        {
            var message = await _messageRepository.GetMessage(id);
            if (message == null)
            {
                return NotFound("Message not found.");
            }
            return Ok(message);
        }

        // 4️ Yeni mesaj oluştur
        [HttpPost]
        public async Task<IActionResult> CreateMessage([FromBody] CreateMessageDto createMessageDto)
        {
            if (createMessageDto == null)
            {
                return BadRequest("Invalid data.");
            }
            await _messageRepository.CreateMessage(createMessageDto);
            return Ok("Message created successfully.");
        }

        // 5️ Mesajı sil
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMessage(int id)
        {
            var message = await _messageRepository.GetMessage(id);
            if (message == null)
            {
                return NotFound("Message not found.");
            }
            await _messageRepository.DeleteMessage(id);
            return Ok("Message deleted successfully.");
        }

        // 6️ Mesajı okundu olarak işaretle
        [HttpPut("mark-as-read/{id}")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var message = await _messageRepository.GetMessage(id);
            if (message == null)
            {
                return NotFound("Message not found.");
            }
            await _messageRepository.MarkAsRead(id);
            return Ok("Message marked as read.");
        }

        // 7️ İki kullanıcı arasındaki tüm mesajları getir
        [HttpGet("chat/{senderId}/{receiverId}")]
        public async Task<IActionResult> GetChatMessages(int senderId, int receiverId)
        {
            var messages = await _messageRepository.GetChatMessages(senderId, receiverId);
            if (messages == null || !messages.Any())
            {
                return NotFound("No chat messages found.");
            }
            return Ok(messages);
        }

        // Kullanıcıya gelen mesajları almak için metod
        [HttpGet("GetSendersInforms/{receiverId}")]
        public async Task<IActionResult> GetSendersInforms(int receiverId)
        {
            try
            {
                var messages = await _messageRepository.GetSendersInforms(receiverId);

                if (messages == null || !messages.Any())
                {
                    return NotFound(new { message = "No messages found" });
                }

                return Ok(messages);
            }
            catch (Exception ex)
            {
                // Hata durumunda
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("user/{id}")]
        public async Task<IActionResult> GetUserInfo(int id)
        {
            var message = await _messageRepository.GetUserInfo(id);
            if (message == null)
            {
                return NotFound("User not found.");
            }
            return Ok(message);
        }
    }
}
