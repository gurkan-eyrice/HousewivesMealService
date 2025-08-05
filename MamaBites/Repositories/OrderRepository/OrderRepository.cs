using Dapper;
using MamaBites_Api.Dtos.OrderDtos;
using MamaBites_Api.Models.DapperContext;
using Microsoft.AspNetCore.Mvc;
using static Hangfire.Storage.JobStorageFeatures;

namespace MamaBites_Api.Repositories.OrderRepository
{
    public class OrderRepository : IOrderRepository
    {
        private readonly Context _context;
        private readonly IConfiguration _configuration;

        public OrderRepository(Context context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }
        public async Task<int> CreateOrder(CreateOrderDto createOrderDto)
        {
            createOrderDto.OrderCode = await GenerateUniqueOrderCodeAsync();

            string query = @"INSERT INTO [Order] (DealerId, BuyerId, PSingleId, Date, Time, DistrictId, CreatedDate, UpdatedDate, OrderCode, IsAccepted, IsActive, IsDelivered, IsPayment, IsReceived, IsHiddenForSeller, IsHiddenForCustomer, IsHiddenForBranch) OUTPUT INSERTED.OrderId VALUES (@dealerId, @buyerId, @pSingleId, @date, @time, @districtId, @createdDate, @updatedDate, @orderCode, @isAccepted, @isActive, @isDelivered, @isPayment, @isReceived, @isHiddenForSeller, @isHiddenForCustomer, @isHiddenForBranch)";

            var parameters = new DynamicParameters();
            parameters.Add("@dealerId", createOrderDto.DealerId);
            parameters.Add("@buyerId", createOrderDto.BuyerId);
            parameters.Add("@pSingleId", createOrderDto.PSingleId);
            parameters.Add("@date", createOrderDto.Date);
            parameters.Add("@time", createOrderDto.Time);
            parameters.Add("@districtId", createOrderDto.DistrictId);
            parameters.Add("@createdDate", createOrderDto.CreatedDate);
            parameters.Add("@updatedDate", createOrderDto.UpdatedDate);
            parameters.Add("@orderCode", createOrderDto.OrderCode);
            parameters.Add("@isAccepted", createOrderDto.IsAccepted);
            parameters.Add("@isActive", createOrderDto.IsActive);
            parameters.Add("@isDelivered", createOrderDto.IsDelivered);
            parameters.Add("@isPayment", createOrderDto.IsPayment);
            parameters.Add("@isReceived", createOrderDto.IsPayment);
            parameters.Add("@isHiddenForSeller", createOrderDto.IsPayment);
            parameters.Add("@isHiddenForCustomer", createOrderDto.IsPayment);
            parameters.Add("@isHiddenForBranch", createOrderDto.IsPayment);
            using (var connection = _context.CreateConnection())
            {
                var orderId = await connection.ExecuteScalarAsync<int>(query, parameters);
                return orderId;
            }
        }

        public async Task DeleteOrder(int id)
        {
            string query = "Delete From [Order] Where OrderId=@orderId";
            var parameters = new DynamicParameters();
            parameters.Add("orderId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<List<ResultOrderDto>> GetAllOrder()
        {
            string query = "Select * From [Order]";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultOrderDto>(query);
                return values.ToList();
            }
        }

        public async Task<GetByIdOrderDto> GetOrder(int id)
        {
            string query = "Select * From [Order] Where OrderId=@orderId";
            var parameters = new DynamicParameters();
            parameters.Add("@orderId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdOrderDto>(query, parameters);
                return values;
            }
        }

        public async Task IsAcceptedIsFalse(int id)
        {
            string query = "Update [Order] Set IsAccepted=0 where OrderId=@orderId";
            var parameters = new DynamicParameters();
            parameters.Add("@orderId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsAcceptedIsTrue(int id)
        {
            string query = "Update [Order] Set IsAccepted=1 where OrderId=@orderId";
            var parameters = new DynamicParameters();
            parameters.Add("@orderId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsActiveIsFalse(int id)
        {
            string query = "Update [Order] Set IsActive=0 where OrderId=@orderId";
            var parameters = new DynamicParameters();
            parameters.Add("@orderId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsActiveIsTrue(int id)
        {
            string query = "Update [Order] Set IsActive=1 where OrderId=@orderId";
            var parameters = new DynamicParameters();
            parameters.Add("@orderId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsDeliveredIsTrue(int id)
        {
            string query = "Update [Order] Set IsDelivered=1 where OrderId=@orderId";
            var parameters = new DynamicParameters();
            parameters.Add("@orderId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsDeliveredIsFalse(int id)
        {
            string query = "Update [Order] Set IsDelivered=0 where OrderId=@orderId";
            var parameters = new DynamicParameters();
            parameters.Add("@orderId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsPaymentIsTrue(int id)
        {
            string query = "Update [Order] Set IsPayment=1 where OrderId=@orderId";
            var parameters = new DynamicParameters();
            parameters.Add("@orderId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsPaymentIsFalse(int id)
        {
            string query = "Update [Order] Set IsPayment=0 where OrderId=@orderId";
            var parameters = new DynamicParameters();
            parameters.Add("@orderId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsReceivedIsTrue(int id)
        {
            string query = "Update [Order] Set IsReceived=1 where OrderId=@orderId";
            var parameters = new DynamicParameters();
            parameters.Add("@orderId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsReceivedIsFalse(int id)
        {
            string query = "Update [Order] Set IsReceived=0 where OrderId=@orderId";
            var parameters = new DynamicParameters();
            parameters.Add("@orderId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsHiddenForSellerIsTrue(int id)
        {
            string query = "Update [Order] Set IsHiddenForSeller=1 where OrderId=@orderId";
            var parameters = new DynamicParameters();
            parameters.Add("@orderId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsHiddenForSellerIsFalse(int id)
        {
            string query = "Update [Order] Set IsHiddenForSeller=0 where OrderId=@orderId";
            var parameters = new DynamicParameters();
            parameters.Add("@orderId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsHiddenForCustomerIsTrue(int id)
        {
            string query = "Update [Order] Set IsHiddenForCustomer=1 where OrderId=@orderId";
            var parameters = new DynamicParameters();
            parameters.Add("@orderId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsHiddenForCustomerIsFalse(int id)
        {
            string query = "Update [Order] Set IsHiddenForCustomer=0 where OrderId=@orderId";
            var parameters = new DynamicParameters();
            parameters.Add("@orderId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsHiddenForBranchIsTrue(int id)
        {
            string query = "Update [Order] Set IsHiddenForBranch=1 where OrderId=@orderId";
            var parameters = new DynamicParameters();
            parameters.Add("@orderId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsHiddenForBranchIsFalse(int id)
        {
            string query = "Update [Order] Set IsHiddenForBranch=0 where OrderId=@orderId";
            var parameters = new DynamicParameters();
            parameters.Add("@orderId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task UpdateDateUpdate(int id)
        {
            string query = "UPDATE [Order] SET UpdatedDate=@updatedDate WHERE OrderId = @orderId";
            var parameters = new DynamicParameters();
            parameters.Add("@updatedDate", DateTime.UtcNow);
            parameters.Add("@orderId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task UpdateOrder(UpdateOrderDto updateOrderDto)
        {
            string query = "Update [Order] Set DealerId=@dealerId,BuyerId=@buyerId,PSingleId=@pSingleId,Date=@date,Time=@time,DistrictId=@districtId,CreatedDate=@createdDate,UpdatedDate=@updatedDate,OrderCode=@orderCode,IsAccepted=@isAccepted,IsActive=@isActive,IsDelivered=@isDelivered,IsPayment=@isPayment,IsReceived=@isReceived,IsHiddenForSeller=@isHiddenForSeller,IsHiddenForCustomer=@isHiddenForCustomer,IsHiddenForBranch=@isHiddenForBranch where OrderId=@orderId";
            var parameters = new DynamicParameters();
            parameters.Add("@dealerId", updateOrderDto.DealerId);
            parameters.Add("@buyerId", updateOrderDto.BuyerId);
            parameters.Add("@pSingleId", updateOrderDto.PSingleId);
            parameters.Add("@date", updateOrderDto.Date);
            parameters.Add("@time", updateOrderDto.Time);
            parameters.Add("@districtId", updateOrderDto.DistrictId);
            parameters.Add("@createdDate", updateOrderDto.CreatedDate);
            parameters.Add("@updatedDate", updateOrderDto.UpdatedDate);
            parameters.Add("@orderCode", updateOrderDto.OrderCode);
            parameters.Add("@isAccepted", updateOrderDto.IsAccepted);
            parameters.Add("@isActive", updateOrderDto.IsActive);
            parameters.Add("@isDelivered", updateOrderDto.IsDelivered);
            parameters.Add("@isPayment", updateOrderDto.IsPayment);
            parameters.Add("@isReceived", updateOrderDto.IsPayment);
            parameters.Add("@isHiddenForSeller", updateOrderDto.IsHiddenForSeller);
            parameters.Add("@isHiddenForCustomer", updateOrderDto.IsHiddenForCustomer);
            parameters.Add("@isHiddenForBranch", updateOrderDto.IsHiddenForBranch);
            parameters.Add("@orderId", updateOrderDto.OrderId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<List<ResultOrderWithPSingleNameDto>> GetOrdersNotApprovedByUserId(int id)
        {
            string query = @"SELECT o.*, p.Name AS PSingleName, p.Price AS PSinglePrice, b.Name AS BuyerFirstName, b.Surname AS BuyerLastName, dist.Name AS DistrictName FROM [Order] o INNER JOIN PropertySingle p ON o.PSingleId = p.PSId INNER JOIN [User] b ON o.BuyerId = b.UserId INNER JOIN [User] dist ON o.DistrictId = dist.UserId WHERE o.IsAccepted = 0 AND o.DealerId = @dealerId Order By o.OrderId Desc";
            var parameters = new DynamicParameters();
            parameters.Add("@dealerId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultOrderWithPSingleNameDto>(query, parameters);
                return values.ToList();
            }
        }

        public async Task<List<ResultOrderWithPSingleNameDto>> GetOrdersActiveByUserId(int id)
        {
            string query = @"SELECT o.*, p.Name AS PSingleName, p.Price AS PSinglePrice, b.Name AS BuyerFirstName, b.Surname AS BuyerLastName, dist.Name AS DistrictName FROM [Order] o INNER JOIN PropertySingle p ON o.PSingleId = p.PSId INNER JOIN [User] b ON o.BuyerId = b.UserId INNER JOIN [User] dist ON o.DistrictId = dist.UserId WHERE o.IsPayment = 1 AND o.IsReceived = 0 AND o.DealerId = @dealerId Order By o.OrderId Desc";
            var parameters = new DynamicParameters();
            parameters.Add("@dealerId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultOrderWithPSingleNameDto>(query, parameters);
                return values.ToList();
            }
        }

        public async Task<List<ResultOrderWithPSingleNameDto>> GetOrdersDeliveredByUserId(int id)
        {
            string query = @"SELECT o.*, p.Name AS PSingleName, p.Price AS PSinglePrice, b.Name AS BuyerFirstName, b.Surname AS BuyerLastName, dist.Name AS DistrictName FROM [Order] o INNER JOIN PropertySingle p ON o.PSingleId = p.PSId INNER JOIN [User] b ON o.BuyerId = b.UserId INNER JOIN [User] dist ON o.DistrictId = dist.UserId WHERE o.IsReceived = 1 AND o.IsHiddenForSeller = 0 AND o.DealerId = @dealerId Order By o.OrderId Desc";
            var parameters = new DynamicParameters();
            parameters.Add("@dealerId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultOrderWithPSingleNameDto>(query, parameters);
                return values.ToList();
            }
        }

        public async Task<List<ResultOrderWithPSingleNameDto>> GetOrdersPaymentWaiterByUserId(int id)
        {
            string query = @"SELECT o.*, p.Name AS PSingleName, p.Price AS PSinglePrice, d.Name AS BuyerFirstName, d.Surname AS BuyerLastName, dist.Name AS DistrictName FROM [Order] o INNER JOIN PropertySingle p ON o.PSingleId = p.PSId INNER JOIN [User] d ON o.BuyerId = d.UserId INNER JOIN [User] dist ON o.DistrictId = dist.UserId WHERE o.IsAccepted = 1 AND o.IsPayment = 0 AND o.DealerId = @dealerId Order By o.OrderId Desc";

            var parameters = new DynamicParameters();
            parameters.Add("@dealerId", id);

            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultOrderWithPSingleNameDto>(query, parameters);
                return values.ToList();
            }
        }

        public async Task<List<ResultOrderWithDealerNameDto>> GetOrdersNotApprovedByCustomerId(int id)
        {
            string query = @"SELECT o.*, p.Name AS PSingleName, p.Price AS PSinglePrice, d.Name AS DealerFirstName, d.Surname AS DealerLastName, dist.Name AS DistrictName FROM [Order] o INNER JOIN PropertySingle p ON o.PSingleId = p.PSId INNER JOIN [User] d ON o.DealerId = d.UserId INNER JOIN [User] dist ON o.DistrictId = dist.UserId WHERE o.IsAccepted = 0 AND o.BuyerId = @buyerId Order By o.OrderId Desc";

            var parameters = new DynamicParameters();
            parameters.Add("@buyerId", id);

            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultOrderWithDealerNameDto>(query, parameters);
                return values.ToList();
            }
        }

        public async Task<List<ResultOrderWithDealerNameDto>> GetOrdersPaymentWaiterByCustomerId(int id)
        {
            string query = @"SELECT o.*, p.Name AS PSingleName, p.Price AS PSinglePrice, d.Name AS DealerFirstName, d.Surname AS DealerLastName, dist.Name AS DistrictName FROM [Order] o INNER JOIN PropertySingle p ON o.PSingleId = p.PSId INNER JOIN [User] d ON o.DealerId = d.UserId INNER JOIN [User] dist ON o.DistrictId = dist.UserId WHERE o.IsAccepted = 1 AND o.IsPayment = 0 AND o.BuyerId = @buyerId Order By o.OrderId Desc";

            var parameters = new DynamicParameters();
            parameters.Add("@buyerId", id);

            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultOrderWithDealerNameDto>(query, parameters);
                return values.ToList();
            }
        }

        public async Task<List<ResultOrderWithDealerNameDto>> GetOrdersActiveByCustomerId(int id)
        {
            string query = @"SELECT o.*, p.Name AS PSingleName, p.Price AS PSinglePrice, b.Name AS DealerFirstName, b.Surname AS DealerLastName, dist.Name AS DistrictName FROM [Order] o INNER JOIN PropertySingle p ON o.PSingleId = p.PSId INNER JOIN [User] b ON o.DealerId = b.UserId INNER JOIN [User] dist ON o.DistrictId = dist.UserId WHERE o.IsPayment = 1 AND o.IsDelivered = 0 AND o.BuyerId = @buyerId Order By o.OrderId Desc";
            var parameters = new DynamicParameters();
            parameters.Add("@buyerId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultOrderWithDealerNameDto>(query, parameters);
                return values.ToList();
            }
        }

        public async Task<List<ResultOrderWithDealerNameDto>> GetOrdersReceivedByCustomerId(int id)
        {
            string query = @"SELECT o.*, p.Name AS PSingleName, p.Price AS PSinglePrice, b.Name AS DealerFirstName, b.Surname AS DealerLastName, dist.Name AS DistrictName FROM [Order] o INNER JOIN PropertySingle p ON o.PSingleId = p.PSId INNER JOIN [User] b ON o.DealerId = b.UserId INNER JOIN [User] dist ON o.DistrictId = dist.UserId WHERE o.IsDelivered = 1 AND o.IsHiddenForCustomer = 0 AND o.BuyerId = @buyerId Order By o.OrderId Desc";
            var parameters = new DynamicParameters();
            parameters.Add("@buyerId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultOrderWithDealerNameDto>(query, parameters);
                return values.ToList();
            }
        }

        public async Task<List<ResultOrderWithBuyerDealerNameDto>> GetOrdersActiveByDistrictId(int id)
        {
            string query = @"SELECT o.*, p.Name AS PSingleName, p.Price AS PSinglePrice, b.Name AS BuyerFirstName, b.Surname AS BuyerLastName, d.Name AS DealerFirstName, d.Surname AS DealerLastName FROM [Order] o INNER JOIN PropertySingle p ON o.PSingleId = p.PSId INNER JOIN [User] b ON o.BuyerId = b.UserId INNER JOIN [User] d ON o.DealerId = d.UserId WHERE o.IsPayment = 1 AND o.IsReceived = 0 AND o.DistrictId = @districtId Order By o.OrderId Desc";
            var parameters = new DynamicParameters();
            parameters.Add("@districtId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultOrderWithBuyerDealerNameDto>(query, parameters);
                return values.ToList();
            }
        }

        public async Task<List<ResultOrderWithBuyerDealerNameDto>> GetOrdersWaiterByDistrictId(int id)
        {
            string query = @"SELECT o.*, p.Name AS PSingleName, p.Price AS PSinglePrice, b.Name AS BuyerFirstName, b.Surname AS BuyerLastName, d.Name AS DealerFirstName, d.Surname AS DealerLastName FROM [Order] o INNER JOIN PropertySingle p ON o.PSingleId = p.PSId INNER JOIN [User] b ON o.BuyerId = b.UserId INNER JOIN [User] d ON o.DealerId = d.UserId WHERE o.IsReceived = 1 AND o.IsDelivered = 0 AND o.DistrictId = @districtId Order By o.OrderId Desc";
            var parameters = new DynamicParameters();
            parameters.Add("@districtId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultOrderWithBuyerDealerNameDto>(query, parameters);
                return values.ToList();
            }
        }

        public async Task<List<ResultOrderWithBuyerDealerNameDto>> GetOrdersPastByDistrictId(int id)
        {
            string query = @"SELECT o.*, p.Name AS PSingleName, p.Price AS PSinglePrice, b.Name AS BuyerFirstName, b.Surname AS BuyerLastName, d.Name AS DealerFirstName, d.Surname AS DealerLastName FROM [Order] o INNER JOIN PropertySingle p ON o.PSingleId = p.PSId INNER JOIN [User] b ON o.BuyerId = b.UserId INNER JOIN [User] d ON o.DealerId = d.UserId WHERE o.IsDelivered = 1 AND o.IsHiddenForBranch = 0 AND o.DistrictId = @districtId Order By o.OrderId Desc";
            var parameters = new DynamicParameters();
            parameters.Add("@districtId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultOrderWithBuyerDealerNameDto>(query, parameters);
                return values.ToList();
            }
        }

        private async Task<string> GenerateUniqueOrderCodeAsync()
        {
            string orderCode;
            bool exists;

            do
            {
                var random = new Random();
                int code = random.Next(100000, 999999);
                orderCode = $"MB-{code}";

                using (var connection = _context.CreateConnection())
                {
                    var query = "SELECT COUNT(1) FROM [Order] WHERE OrderCode = @orderCode";
                    exists = await connection.ExecuteScalarAsync<bool>(query, new { orderCode });
                }
            }
            while (exists);

            return orderCode;
        }
    }
}
