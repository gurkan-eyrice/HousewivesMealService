using Hangfire;
using MamaBites_Api.Dtos.UserDtos;
using MamaBites_Api.Repositories.UserRepository;
using MamaBites_Api.Tools;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UsersController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetUserList()
        {
            var value = await _userRepository.GetAllUser();
            return Ok(value);
        }

        [HttpGet("GetAllUserWithRoleId")]
        public async Task<IActionResult> GetAllUserWithRoleId()
        {
            var value = await _userRepository.GetAllUserWithRoleId();
            return Ok(value);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserDto createUserDto)
        {
            await _userRepository.CreateUser(createUserDto);
            return Ok("Kullanıcı Başarılı Bir Şekilde Eklendi");
        }

        [HttpPost("CreateAndReturnId")]
        public async Task<IActionResult> CreateUserAndReturnId(CreateUserDto createUserDto)
        {
            int userId = await _userRepository.CreateUserAndReturnId(createUserDto);
            BackgroundJob.Schedule<RequestTimeoutService>(service => service.DeleteUserIfNotConfirmed(userId), TimeSpan.FromMinutes(1));
            return Ok(new { message = "Kullanıcı eklendi", userId = userId });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            await _userRepository.DeleteUser(id);
            return Ok("Kullanıcı Başarılı Bir Şekilde Silindi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateUser(UpdateUserDto updateUserDto)
        {
            await _userRepository.UpdateUser(updateUserDto);
            return Ok("Kullanıcı Başarıyla Güncellendi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var value = await _userRepository.GetUser(id);
            return Ok(value);
        }

        [HttpGet("GetUserWithRoleId/{id}")]
        public async Task<IActionResult> GetUserWithRoleId(int id)
        {
            var value = await _userRepository.GetUserWithRoleId(id);
            return Ok(value);
        }

        [HttpGet("UpdateConfirmCode")]
        public async Task<IActionResult> UpdateConfirmCode(int confirmCode, int userId)
        {
            _userRepository.UpdateConfirmCode(confirmCode, userId);
            return Ok("Kod Değiştirildi");
        }

        [HttpGet("IsActiveIsTrue/{id}")]
        public async Task<IActionResult> IsActiveIsTrue(int id)
        {
            _userRepository.IsActiveIsTrue(id);
            return Ok("Kullanıcı, Artık Aktif");
        }

        [HttpGet("IsActiveIsFalse/{id}")]
        public async Task<IActionResult> IsActiveIsFalse(int id)
        {
            _userRepository.IsActiveIsFalse(id);
            return Ok("Kullanıcı, Artık Pasif");
        }

        [HttpGet("IsPopularIsTrue/{id}")]
        public async Task<IActionResult> IsPopularIsTrue(int id)
        {
            _userRepository.IsPopularIsTrue(id);
            return Ok("Kullanıcı, Popüler Kullanıcılar Arasına Eklendi");
        }

        [HttpGet("IsPopularIsFalse/{id}")]
        public async Task<IActionResult> IsPopularIsFalse(int id)
        {
            _userRepository.IsPopularIsFalse(id);
            return Ok("Kullanıcı, Popüler Kullanıcılar Arasından Çıkarıldı");
        }

        [HttpGet("GetAllUserWaiter")]
        public async Task<IActionResult> GetAllUserWaiter()
        {
            var value = await _userRepository.GetAllUserWaiter();
            return Ok(value);
        }

        [HttpGet("ApproveUser/{id}")]
        public async Task<IActionResult> ApproveUser(int id)
        {
            _userRepository.ApproveUser(id);
            return Ok("Kullanıcı Başarıyla Aktifleştirildi");
        }

        [HttpGet("GetApprovedUser")]
        public async Task<IActionResult> GetApprovedUser()
        {
            var value = await _userRepository.GetApprovedUser();
            return Ok(value);
        }

        [HttpGet("GetAllCustomer")]
        public async Task<IActionResult> GetAllCustomer()
        {
            var value = await _userRepository.GetAllCustomer();
            return Ok(value);
        }

        [HttpGet("GetAllBranch")]
        public async Task<IActionResult> GetAllBranch()
        {
            var value = await _userRepository.GetAllBranch();
            return Ok(value);
        }

        [HttpPut("SavePasswordResetTokenToDatabase")]
        public async Task<IActionResult> SavePasswordResetTokenToDatabase(int userId, string token)
        {
            await _userRepository.SavePasswordResetTokenToDatabase(userId, token);
            return Ok("Kullanıcı Başarıyla Güncellendi");
        }

        [HttpPut("UpdateUserWithToken")]
        public async Task<IActionResult> UpdateUserWithToken(UpdateUserWithTokenDto updateUserWithTokenDto)
        {
            await _userRepository.UpdateUserWithToken(updateUserWithTokenDto);
            return Ok("Kullanıcı Başarıyla Güncellendi");
        }
    }
}