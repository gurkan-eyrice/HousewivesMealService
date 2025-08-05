using Dapper;
using MamaBites_Api.Dtos.LoginDtos;
using MamaBites_Api.Dtos.UserDtos;
using MamaBites_Api.Models.DapperContext;
using MamaBites_Api.Tools;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MamaBites_Api.Repositories.LoginRepository
{
    public class AuthService : IAuthService
    {
        private readonly Context _context;
        private readonly IConfiguration _configuration;

        public AuthService(Context context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<string> LoginAsync(LoginRequestDTO loginRequest)
        {
            var query = "SELECT * FROM [User] WHERE UserName = @Username";
            var parameters = new DynamicParameters();
            parameters.Add("@Username", loginRequest.Username);
            using (var connection = _context.CreateConnection())
            {
                var user = await connection.QueryFirstOrDefaultAsync<ResultUserWithRoleIdDto>(query, parameters);
                if (user == null)
                {
                    throw new UnauthorizedAccessException("Kullanıcı adı veya şifre hatalı.");
                }

                var passwordHasher = new PasswordHasher<object>();
                var result = passwordHasher.VerifyHashedPassword(null, user.PasswordHash, loginRequest.Password);

                if (result == PasswordVerificationResult.Failed)
                {
                    throw new UnauthorizedAccessException("Kullanıcı adı veya şifre hatalı.");
                }

                if (user.IsActive == false)
                {
                    throw new UnauthorizedAccessException("Hesabınız aktif değil. Lütfen yöneticiyle iletişime geçin.");
                }

                var token = GenerateJwtToken(user);
                return token;
            }
        }

        public string GenerateJwtToken(ResultUserWithRoleIdDto user)
        {
            var claims = new[]
            {
        new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
        new Claim(ClaimTypes.Name, user.UserName),
        new Claim(ClaimTypes.Role, user.Role.ToString())
    };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtTokenDefaults.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: JwtTokenDefaults.ValidIssuer, // Doğru Issuer kullanıldı
                audience: JwtTokenDefaults.ValidAudience, // Audience de buradan alındı
                claims: claims,
                expires: DateTime.Now.AddMinutes(JwtTokenDefaults.Expire), // Süre sabit üzerinden alındı
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
