using System.Threading.Tasks;
using BLL.Interfaces;
using DAL.Interfaces;
using Entity.Common;
using Entity.DTOs;
using Microsoft.EntityFrameworkCore;

namespace BLL.Implementation
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuthService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<LoginResultDto>> LoginAsync(string username, string password)
        {
            username = username?.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return Result<LoginResultDto>.Fail("Vui lòng nhập tài khoản và mật khẩu.");
            }

            var user = await _unitOfWork.UserAccountRepository
                .Query(x => x.IsActive && x.Username == username)
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return Result<LoginResultDto>.Fail("Tài khoản hoặc mật khẩu không đúng.");
            }

            if (user.PasswordHash != password)
            {
                return Result<LoginResultDto>.Fail("Tài khoản hoặc mật khẩu không đúng.");
            }

            var dto = new LoginResultDto
            {
                UserAccountId = user.UserAccountId,
                Username = user.Username,
                RoleName = user.RoleName
            };

            return Result<LoginResultDto>.Ok(dto);
        }
    }
}
