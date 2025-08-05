using MamaBites_Api.Dtos.UserDtos;

namespace MamaBites_Api.Repositories.UserRepository
{
    public interface IUserRepository
    {
        Task<List<ResultUserDto>> GetAllUser();
        Task<List<ResultUserWithRoleIdDto>> GetAllUserWithRoleId();
        Task CreateUser(CreateUserDto createUserDto);
        Task DeleteUser(int id);
        Task UpdateUser(UpdateUserDto updateUserDto);
        Task<GetByIdUserDto> GetUser(int id);
        Task<GetByIdUserWithRoleIdDto> GetUserWithRoleId(int id);
        Task IsActiveIsTrue(int id);
        Task IsActiveIsFalse(int id);
        Task IsPopularIsTrue(int id);
        Task IsPopularIsFalse(int id);
        Task<List<ResultUserWithRoleIdDto>> GetAllUserWaiter();
        Task ApproveUser(int id);
        Task<List<ResultUserDto>> GetApprovedUser();
        Task<List<ResultUserDto>> GetAllCustomer();
        Task<List<ResultUserDto>> GetAllBranch();
        Task SavePasswordResetTokenToDatabase(int userId, string token);
        Task UpdateUserWithToken(UpdateUserWithTokenDto updateUserWithTokenDto);
        Task<int> CreateUserAndReturnId(CreateUserDto createUserDto);
        Task UpdateConfirmCode(int confirmCode, int userId);
    }
}
