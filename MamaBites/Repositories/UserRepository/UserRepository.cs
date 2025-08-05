using Dapper;
using MamaBites_Api.Dtos.UserDtos;
using MamaBites_Api.Models.DapperContext;
using Microsoft.Data.SqlClient;

namespace MamaBites_Api.Repositories.UserRepository
{
    public class UserRepository : IUserRepository
    {
        private Context _context;

        public UserRepository(Context context)
        {
            _context = context;
        }
        public async Task ApproveUser(int id)
        {
            string query = "UPDATE [User] SET Role = @roleId, IsActive = @isActive WHERE UserId = @userId";

            int roleId = 2;
            int isActive = 1;
            var parameters = new DynamicParameters();
            parameters.Add("@roleId", roleId);
            parameters.Add("@isActive", isActive);
            parameters.Add("@userId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task UpdateConfirmCode(int confirmCode, int userId)
        {
            string query = "UPDATE [User] SET ConfirmCode = @confirmCode WHERE UserId = @userId";
            var parameters = new DynamicParameters();
            parameters.Add("@confirmCode", confirmCode);
            parameters.Add("@userId", userId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task CreateUser(CreateUserDto createUserDto)
        {
            string query = "insert into [User] (UserName,Name,Surname,BirthDate,Email,PhoneNumber,City,Region,PostalCode,Neighbourhood,Street,BuildingNumber,Apartment,Address,ImgUrl,Description,CreatedDate,UpdatedDate,IsActive,IsPopular,Role,PasswordHash,IsConfirm,ConfirmCode) values (@userName,@name,@surname,@birthDate,@email,@phoneNumber,@city,@region,@postalCode,@neighbourhood,@street,@buildingNumber,@apartment,@address,@imgUrl,@description,@createdDate,@updatedDate,@isActive,@isPopular,@role,@passwordHash,@isConfirm,@confirmCode)";
            var parameters = new DynamicParameters();
            parameters.Add("@userName", createUserDto.UserName);
            parameters.Add("@name", createUserDto.Name);
            parameters.Add("@surname", createUserDto.Surname);
            parameters.Add("@birthDate", createUserDto.BirthDate);
            parameters.Add("@email", createUserDto.Email);
            parameters.Add("@phoneNumber", createUserDto.PhoneNumber);
            parameters.Add("@city", createUserDto.City);
            parameters.Add("@region", createUserDto.Region);
            parameters.Add("@postalCode", createUserDto.PostalCode);
            parameters.Add("@neighbourhood", createUserDto.Neighbourhood);
            parameters.Add("@street", createUserDto.Street);
            parameters.Add("@buildingNumber", createUserDto.BuildingNumber);
            parameters.Add("@apartment", createUserDto.Apartment);
            parameters.Add("@address", createUserDto.Address);
            parameters.Add("@imgUrl", createUserDto.ImgUrl);
            parameters.Add("@description", createUserDto.Description);
            parameters.Add("@createdDate", DateTime.UtcNow);
            parameters.Add("@updatedDate", DateTime.UtcNow);
            parameters.Add("@isActive", createUserDto.IsActive);
            parameters.Add("@isPopular", createUserDto.IsPopular);
            parameters.Add("@role", createUserDto.Role);
            parameters.Add("@passwordHash", createUserDto.PasswordHash);
            parameters.Add("@isConfirm", createUserDto.IsConfirm);
            parameters.Add("@confirmCode", createUserDto.ConfirmCode);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task DeleteUser(int id)
        {
            string query = "Delete From [User] Where UserId=@userId";
            var parameters = new DynamicParameters();
            parameters.Add("userId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<List<ResultUserDto>> GetAllUser()
        {
            string query = @"SELECT u.UserId, u.UserName, u.Name, u.Surname, u.BirthDate, u.Email, u.PhoneNumber, u.City, u.Region, u.PostalCode, u.Neighbourhood, u.Street, u.BuildingNumber, u.Apartment, u.Address, u.ImgUrl, u.Description, u.CreatedDate, u.UpdatedDate, u.IsActive, u.IsPopular, u.IsConfirm,u.ConfirmCode, r.RoleName FROM [User] u INNER JOIN Role r ON u.Role = r.RoleId";

            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultUserDto>(query);
                return values.ToList();
            }
        }

        public async Task<List<ResultUserWithRoleIdDto>> GetAllUserWaiter()
        {
            string query = @"SELECT u.UserId, u.UserName, u.Name, u.Surname, u.BirthDate, u.Email, u.PhoneNumber, u.City, u.Region, u.PostalCode, u.Neighbourhood, u.Street, u.BuildingNumber, u.Apartment, u.Address, u.ImgUrl, u.Description, u.CreatedDate, u.UpdatedDate, u.IsActive, u.IsPopular, u.IsConfirm,u.ConfirmCode, u.Role, u.PasswordHash FROM [User] u WHERE u.Role = @roleId AND u.IsConfirm = @isConfirm";

            int isConfirm = 1;
            int roleId = 5;
            var parameters = new DynamicParameters();
            parameters.Add("@roleId", roleId);
            parameters.Add("@isConfirm", isConfirm);

            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultUserWithRoleIdDto>(query, parameters);
                return values.ToList();
            }
        }

        public async Task<List<ResultUserWithRoleIdDto>> GetAllUserWithRoleId()
        {
            string query = @"SELECT u.UserId, u.UserName, u.Name, u.Surname, u.BirthDate, u.Email, u.PhoneNumber, u.City, u.Region, u.PostalCode, u.Neighbourhood, u.Street, u.BuildingNumber, u.Apartment, u.Address, u.ImgUrl, u.Description, u.CreatedDate, u.UpdatedDate, u.IsActive, u.IsPopular, u.Role, u.PasswordHash, u.IsConfirm,u.ConfirmCode, u.ResetToken, u.ResetTokenExpiration  FROM [User] u ";

            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultUserWithRoleIdDto>(query);
                return values.ToList();
            }
        }

        public async Task<List<ResultUserDto>> GetApprovedUser()
        {
            string query = @"SELECT u.UserId, u.UserName, u.Name, u.Surname, u.BirthDate, u.Email, u.PhoneNumber, u.City, u.Region, u.PostalCode, u.Neighbourhood, u.Street, u.BuildingNumber, u.Apartment, u.Address, u.ImgUrl, u.Description, u.CreatedDate, u.UpdatedDate, u.IsActive, u.IsPopular, u.IsConfirm,u.ConfirmCode, r.RoleName FROM [User] u INNER JOIN Role r ON u.Role = r.RoleId WHERE u.Role = 2";

            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultUserDto>(query);
                return values.ToList();
            }
        }

        public async Task<List<ResultUserDto>> GetAllCustomer()
        {
            string query = @"SELECT u.UserId, u.UserName, u.Name, u.Surname, u.BirthDate, u.Email, u.PhoneNumber, u.City, u.Region, u.Neighbourhood, u.ImgUrl, u.Description, u.CreatedDate, u.UpdatedDate, u.IsActive, u.IsConfirm,u.ConfirmCode, r.RoleName FROM [User] u INNER JOIN Role r ON u.Role = r.RoleId WHERE u.Role = 3";

            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultUserDto>(query);
                return values.ToList();
            }
        }

        public async Task<List<ResultUserDto>> GetAllBranch()
        {
            string query = @"SELECT u.UserId, u.Name, u.UserName, u.Email, u.PhoneNumber, u.City, u.Region, u.PostalCode, u.Neighbourhood, u.Street, u.BuildingNumber, u.Apartment, u.Address, u.ImgUrl, u.Description, u.CreatedDate, u.UpdatedDate, u.IsActive, r.RoleName FROM [User] u INNER JOIN Role r ON u.Role = r.RoleId WHERE u.Role = 4";

            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultUserDto>(query);
                return values.ToList();
            }
        }

        public async Task<GetByIdUserDto> GetUser(int id)
        {
            string query = @"SELECT u.UserId, u.UserName, u.Name, u.Surname, u.BirthDate, u.Email, u.PhoneNumber, u.City, u.Region, u.PostalCode, u.Neighbourhood, u.Street, u.BuildingNumber, u.Apartment, u.Address, u.ImgUrl, u.Description, u.CreatedDate, u.UpdatedDate, u.IsActive, u.IsPopular, u.IsConfirm, u.ConfirmCode, r.RoleName FROM [User] u INNER JOIN Role r ON u.Role = r.RoleId WHERE u.UserId = @userId";  // UserId'yi filtreliyoruz

            var parameters = new DynamicParameters();
            parameters.Add("@userId", id);

            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdUserDto>(query, parameters);
                return values;
            }
        }

        public async Task<GetByIdUserWithRoleIdDto> GetUserWithRoleId(int id)
        {
            string query = @"SELECT u.UserId, u.UserName, u.Name, u.Surname, u.BirthDate, u.Email, u.PhoneNumber, u.City, u.Region, u.PostalCode, u.Neighbourhood, u.Street, u.BuildingNumber, u.Apartment, u.Address, u.ImgUrl, u.Description, u.CreatedDate, u.UpdatedDate, u.IsActive, u.IsPopular, u.IsConfirm,u.ConfirmCode, u.Role, u.PasswordHash, u.ResetToken, u.ResetTokenExpiration  FROM [User] u WHERE u.UserId = @userId";  // UserId'yi filtreliyoruz

            var parameters = new DynamicParameters();
            parameters.Add("@userId", id);

            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdUserWithRoleIdDto>(query, parameters);
                return values;
            }
        }

        public async Task IsActiveIsFalse(int id)
        {
            string query = "Update [User] Set IsActive=0 where UserId=@userId";
            var parameters = new DynamicParameters();
            parameters.Add("@userId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsActiveIsTrue(int id)
        {
            string query = "Update [User] Set IsActive=1 where UserId=@userId";
            var parameters = new DynamicParameters();
            parameters.Add("@userId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsPopularIsFalse(int id)
        {
            string query = "Update [User] Set IsPopular=0 where UserId=@userId";
            var parameters = new DynamicParameters();
            parameters.Add("@userId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsPopularIsTrue(int id)
        {
            string query = "Update [User] Set IsPopular=1 where UserId=@userId";
            var parameters = new DynamicParameters();
            parameters.Add("@userId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task SavePasswordResetTokenToDatabase(int userId, string token)
        {
            var query = "UPDATE [User] SET ResetToken=@Token,ResetTokenExpiration=@Expiration WHERE UserId=@UserId";
            var parameters = new DynamicParameters();
            parameters.Add("@Token", token);
            parameters.Add("@Expiration", DateTime.UtcNow.AddMinutes(15));
            parameters.Add("@UserId", userId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task UpdateUser(UpdateUserDto updateUserDto)
        {
            string query = "Update [User] Set UserName=@userName,Name=@name,Surname=@surname,BirthDate=@birthDate,Email=@email,PhoneNumber=@phoneNumber,City=@city,Region=@region,PostalCode=@postalCode,Neighbourhood=@neighbourhood,Street=@street,BuildingNumber=@buildingNumber,Apartment=@apartment,Address=@address,ImgUrl=@imgUrl,Description=@description,UpdatedDate=@updatedDate,IsActive=@isActive,IsPopular=@isPopular,Role=@role,PasswordHash=@passwordHash,IsConfirm=@isConfirm,ConfirmCode=@confirmCode Where UserId=@userId";
            var parameters = new DynamicParameters();
            parameters.Add("@userName", updateUserDto.UserName);
            parameters.Add("@name", updateUserDto.Name);
            parameters.Add("@surname", updateUserDto.Surname);
            parameters.Add("@birthDate", updateUserDto.BirthDate);
            parameters.Add("@email", updateUserDto.Email);
            parameters.Add("@phoneNumber", updateUserDto.PhoneNumber);
            parameters.Add("@city", updateUserDto.City);
            parameters.Add("@region", updateUserDto.Region);
            parameters.Add("@postalCode", updateUserDto.PostalCode);
            parameters.Add("@neighbourhood", updateUserDto.Neighbourhood);
            parameters.Add("@street", updateUserDto.Street);
            parameters.Add("@buildingNumber", updateUserDto.BuildingNumber);
            parameters.Add("@apartment", updateUserDto.Apartment);
            parameters.Add("@address", updateUserDto.Address);
            parameters.Add("@imgUrl", updateUserDto.ImgUrl);
            parameters.Add("@description", updateUserDto.Description);
            parameters.Add("@updatedDate", DateTime.UtcNow);
            parameters.Add("@isActive", updateUserDto.IsActive);
            parameters.Add("@isPopular", updateUserDto.IsPopular);
            parameters.Add("@role", updateUserDto.Role);
            parameters.Add("@passwordHash", updateUserDto.PasswordHash);
            parameters.Add("@isConfirm", updateUserDto.IsConfirm);
            parameters.Add("@confirmCode", updateUserDto.ConfirmCode);
            parameters.Add("@userId", updateUserDto.UserId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task UpdateUserWithToken(UpdateUserWithTokenDto updateUserWithTokenDto)
        {
            string query = "Update [User] Set UserName=@userName,Name=@name,Surname=@surname,BirthDate=@birthDate,Email=@email,PhoneNumber=@phoneNumber,City=@city,Region=@region,PostalCode=@postalCode,Neighbourhood=@neighbourhood,Street=@street,BuildingNumber=@buildingNumber,Apartment=@apartment,Address=@address,ImgUrl=@imgUrl,Description=@description,UpdatedDate=@updatedDate,IsActive=@isActive,IsPopular=@isPopular,Role=@role,PasswordHash=@passwordHash,IsConfirm=@isConfirm,ConfirmCode=@confirmCode,ResetToken=@token,ResetTokenExpiration=@expiration Where UserId=@userId";
            var parameters = new DynamicParameters();
            parameters.Add("@userName", updateUserWithTokenDto.UserName);
            parameters.Add("@name", updateUserWithTokenDto.Name);
            parameters.Add("@surname", updateUserWithTokenDto.Surname);
            parameters.Add("@birthDate", updateUserWithTokenDto.BirthDate);
            parameters.Add("@email", updateUserWithTokenDto.Email);
            parameters.Add("@phoneNumber", updateUserWithTokenDto.PhoneNumber);
            parameters.Add("@city", updateUserWithTokenDto.City);
            parameters.Add("@region", updateUserWithTokenDto.Region);
            parameters.Add("@postalCode", updateUserWithTokenDto.PostalCode);
            parameters.Add("@neighbourhood", updateUserWithTokenDto.Neighbourhood);
            parameters.Add("@street", updateUserWithTokenDto.Street);
            parameters.Add("@buildingNumber", updateUserWithTokenDto.BuildingNumber);
            parameters.Add("@apartment", updateUserWithTokenDto.Apartment);
            parameters.Add("@address", updateUserWithTokenDto.Address);
            parameters.Add("@imgUrl", updateUserWithTokenDto.ImgUrl);
            parameters.Add("@description", updateUserWithTokenDto.Description);
            parameters.Add("@updatedDate", DateTime.UtcNow);
            parameters.Add("@isActive", updateUserWithTokenDto.IsActive);
            parameters.Add("@isPopular", updateUserWithTokenDto.IsPopular);
            parameters.Add("@role", updateUserWithTokenDto.Role);
            parameters.Add("@passwordHash", updateUserWithTokenDto.PasswordHash);
            parameters.Add("@isConfirm", updateUserWithTokenDto.IsConfirm);
            parameters.Add("@confirmCode", updateUserWithTokenDto.ConfirmCode);
            parameters.Add("@token", updateUserWithTokenDto.ResetToken);
            parameters.Add("@expiration", updateUserWithTokenDto.ResetTokenExpiration);
            parameters.Add("@userId", updateUserWithTokenDto.UserId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<int> CreateUserAndReturnId(CreateUserDto createUserDto)
        {
            string query = "insert into [User] (UserName,Name,Surname,BirthDate,Email,PhoneNumber,City,Region,PostalCode,Neighbourhood,Street,BuildingNumber,Apartment,Address,ImgUrl,Description,CreatedDate,UpdatedDate,IsActive,IsPopular,Role,PasswordHash,IsConfirm,ConfirmCode) values (@userName,@name,@surname,@birthDate,@email,@phoneNumber,@city,@region,@postalCode,@neighbourhood,@street,@buildingNumber,@apartment,@address,@imgUrl,@description,@createdDate,@updatedDate,@isActive,@isPopular,@role,@passwordHash,@isConfirm,@confirmCode);SELECT CAST(SCOPE_IDENTITY() as int);";
            var parameters = new DynamicParameters();
            parameters.Add("@userName", createUserDto.UserName);
            parameters.Add("@name", createUserDto.Name);
            parameters.Add("@surname", createUserDto.Surname);
            parameters.Add("@birthDate", createUserDto.BirthDate);
            parameters.Add("@email", createUserDto.Email);
            parameters.Add("@phoneNumber", createUserDto.PhoneNumber);
            parameters.Add("@city", createUserDto.City);
            parameters.Add("@region", createUserDto.Region);
            parameters.Add("@postalCode", createUserDto.PostalCode);
            parameters.Add("@neighbourhood", createUserDto.Neighbourhood);
            parameters.Add("@street", createUserDto.Street);
            parameters.Add("@buildingNumber", createUserDto.BuildingNumber);
            parameters.Add("@apartment", createUserDto.Apartment);
            parameters.Add("@address", createUserDto.Address);
            parameters.Add("@imgUrl", createUserDto.ImgUrl);
            parameters.Add("@description", createUserDto.Description);
            parameters.Add("@createdDate", DateTime.UtcNow);
            parameters.Add("@updatedDate", DateTime.UtcNow);
            parameters.Add("@isActive", createUserDto.IsActive);
            parameters.Add("@isPopular", createUserDto.IsPopular);
            parameters.Add("@role", createUserDto.Role);
            parameters.Add("@passwordHash", createUserDto.PasswordHash);
            parameters.Add("@isConfirm", createUserDto.IsConfirm);
            parameters.Add("@confirmCode", createUserDto.ConfirmCode);
            using (var connection = _context.CreateConnection())
            {
                int newUserId = await connection.QuerySingleAsync<int>(query, parameters);
                return newUserId;
            }
        }
    }
}
