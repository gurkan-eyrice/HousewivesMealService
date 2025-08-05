using Dapper;
using MamaBites_Api.Dtos.MessageDtos;
using MamaBites_Api.Models.DapperContext;

namespace MamaBites_Api.Repositories.MessageRepository
{
    public class MessageRepository : IMessageRepository
    {
        private readonly Context _context;

        public MessageRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateMessage(CreateMessageDto createMessageDto)
        {
            string query = @"INSERT INTO Messages (SenderId, ReceiverId, MContent, CreatedDate, IsRead) 
                         VALUES (@SenderId, @ReceiverId, @MContent, @CreatedDate, @IsRead)";
            var parameters = new DynamicParameters();
            parameters.Add("@SenderId", createMessageDto.SenderId);
            parameters.Add("@ReceiverId", createMessageDto.ReceiverId);
            parameters.Add("@MContent", createMessageDto.MContent);
            parameters.Add("@CreatedDate", DateTime.UtcNow);
            parameters.Add("@IsRead", false);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task DeleteMessage(int id)
        {
            string query = @"DELETE FROM Messages WHERE MessageId = @messageId";
            var parameters = new DynamicParameters();
            parameters.Add("@messageId", id);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<List<ResultMessageDto>> GetChatMessages(int senderId, int receiverId)
        {
            string query = @"SELECT * FROM Messages WHERE (SenderId = @SenderId AND ReceiverId = @ReceiverId) OR (SenderId = @ReceiverId AND ReceiverId = @SenderId) ORDER BY CreatedDate ASC";

            var parameters = new DynamicParameters();
            parameters.Add("@SenderId", senderId);
            parameters.Add("@ReceiverId", receiverId);

            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultMessageDto>(query, parameters);
                return values.ToList();
            }
        }

        public async Task<List<ResultMessageDto>> GetInboxMessages(int receiverId)
        {
            string query = @"SELECT * FROM Messages WHERE ReceiverId = @ReceiverId ORDER BY CreatedDate DESC";
            var parameters = new DynamicParameters();
            parameters.Add("@ReceiverId", receiverId);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultMessageDto>(query, parameters);
                return values.ToList();
            }
        }

        public async Task<GetByIdMessageDto> GetMessage(int id)
        {
            string query = @"SELECT * FROM Messages WHERE MessageId = @messageId";
            var parameters = new DynamicParameters();
            parameters.Add("@messageId", id);

            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdMessageDto>(query, parameters);
                return values;
            }
        }

        public async Task<List<ResultMessageDto>> GetSentMessages(int senderId)
        {
            string query = @"SELECT * FROM Messages WHERE SenderId = @SenderId ORDER BY CreatedDate DESC";
            var parameters = new DynamicParameters();
            parameters.Add("@SenderId", senderId);

            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultMessageDto>(query, parameters);
                return values.ToList();
            }
        }

        public async Task MarkAsRead(int id)
        {
            string query = @"UPDATE Messages SET IsRead = 1 WHERE MessageId = @messageId";
            var parameters = new DynamicParameters();
            parameters.Add("@messageId", id);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<List<ResultMessageSenderInfoDto>> GetSendersInforms(int userId)
        {
            string query = @"WITH LastMessages AS (SELECT m.messageId,m.SenderId,m.ReceiverId,m.MContent,m.CreatedDate,CASE WHEN m.SenderId = @UserId THEN m.ReceiverId ELSE m.SenderId END AS ChatPartnerId,ROW_NUMBER() OVER (PARTITION BY CASE WHEN m.SenderId = @UserId THEN m.ReceiverId ELSE m.SenderId END ORDER BY m.CreatedDate DESC) AS rn FROM Messages m WHERE m.SenderId = @UserId OR m.ReceiverId = @UserId) SELECT lm.ChatPartnerId AS SenderId,u.Name,u.Surname,u.ImgUrl,lm.MContent,lm.CreatedDate FROM LastMessages lm INNER JOIN [User] u ON u.UserId = lm.ChatPartnerId WHERE lm.rn = 1 ORDER BY lm.CreatedDate DESC;";

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);

            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultMessageSenderInfoDto>(query, parameters);
                return values.ToList();
            }
        }


        public async Task<GetUserInfosDto> GetUserInfo(int id)
        {
            string query = @"SELECT Name, Surname, ImgUrl FROM [User] WHERE UserId = @userId";
            var parameters = new DynamicParameters();
            parameters.Add("@userId", id);

            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetUserInfosDto>(query, parameters);
                return values;
            }
        }
    }
}
