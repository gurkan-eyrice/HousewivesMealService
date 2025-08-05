using Dapper;
using Microsoft.Data.SqlClient;

namespace MamaBites_Api.Tools
{
    public class RequestTimeoutService
    {
        private readonly IConfiguration _configuration;

        public RequestTimeoutService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task DeleteRequestIfNotApprovedAsync(int requestId)
        {
            var connectionString = _configuration.GetConnectionString("connection");

            using (var connection = new SqlConnection(connectionString))
            {
                var request = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "SELECT IsAccepted FROM [Order] WHERE OrderId = @Id",
                    new { Id = requestId });

                if (request != null && (request.IsAccepted == null || request.IsAccepted == false))
                {
                    await connection.ExecuteAsync(
                        "DELETE FROM [Order] WHERE OrderId = @Id",
                        new { Id = requestId });
                }
            }
        }

        public async Task DeleteRequestIfNotPaymentAsync(int requestId)
        {
            var connectionString = _configuration.GetConnectionString("connection");

            using (var connection = new SqlConnection(connectionString))
            {
                var request = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "SELECT IsPayment FROM [Order] WHERE OrderId = @Id",
                    new { Id = requestId });

                if (request != null && (request.IsPayment == null || request.IsPayment == false))
                {
                    await connection.ExecuteAsync(
                        "DELETE FROM [Order] WHERE OrderId = @Id",
                        new { Id = requestId });
                }
            }
        }

        public async Task DeleteUserIfNotConfirmed(int requestId)
        {
            var connectionString = _configuration.GetConnectionString("connection");

            using (var connection = new SqlConnection(connectionString))
            {
                var isConfirmed = await connection.QueryFirstOrDefaultAsync<bool?>(
                    "SELECT IsConfirm FROM [User] WHERE UserId = @Id",
                    new { Id = requestId });

                if (isConfirmed.HasValue && isConfirmed.Value == false)
                {
                    await connection.ExecuteAsync(
                        "DELETE FROM Documents WHERE UserId = @UserId",
                        new { UserId = requestId });

                    await connection.ExecuteAsync(
                        "DELETE FROM [User] WHERE UserId = @Id",
                        new { Id = requestId });
                }
            }
        }
    }
}
