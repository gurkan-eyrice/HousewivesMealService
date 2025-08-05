using MamaBites_Api.Dtos.LoginDtos;

namespace MamaBites_Api.Repositories.LoginRepository
{
    public interface IAuthService
    {
        Task<string> LoginAsync(LoginRequestDTO loginRequest);
    }
}
