using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Project.Core.Enums;
using Project.Core.Interfaces.Persistence;
using Project.Core.Models;
using Project.Service.DTOs.Auth;
using Project.Service.Interfaces;

namespace Project.Service.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IUnitOfWork _unitOfWork;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _unitOfWork = unitOfWork;
        }

        public async Task RegisterAsync(RegisterDto dto)
        {
            string email = dto.Email.Trim();
            string phone = dto.PhoneNumber.Trim();

            if (await _userManager.FindByEmailAsync(email) != null)
                throw new ArgumentException("Email này đã được đăng ký.");

            if (await _userManager.Users.AnyAsync(u => u.PhoneNumber == phone))
                throw new ArgumentException("Số điện thoại này đã được đăng ký.");

            var user = new ApplicationUser
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                UserName = email,
                PhoneNumber = phone,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            // Tạo user và gán role là 2 bước lưu riêng -> bọc Transaction để lỗi giữa chừng sẽ rollback hết
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var createResult = await _userManager.CreateAsync(user, dto.Password);
                if (!createResult.Succeeded)
                    throw new ArgumentException(string.Join("; ", createResult.Errors.Select(e => e.Description)));

                if (!await _roleManager.RoleExistsAsync("User"))
                    await _roleManager.CreateAsync(new IdentityRole("User"));

                var roleResult = await _userManager.AddToRoleAsync(user, "User");
                if (!roleResult.Succeeded)
                    throw new ArgumentException(string.Join("; ", roleResult.Errors.Select(e => e.Description)));

                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task<LoginResult> LoginAsync(string email, string password)
        {
            var user = await _userManager.FindByEmailAsync(email.Trim());
            if (user == null)
                return new LoginResult { Status = LoginStatus.InvalidCredentials };

            if (!user.IsActive)
                return new LoginResult { Status = LoginStatus.InActive };

            if (await _userManager.IsLockedOutAsync(user))
                return new LoginResult { Status = LoginStatus.TemporarilyLocked, LockoutEnd = user.LockoutEnd };

            bool ok = await _userManager.CheckPasswordAsync(user, password);
            if (!ok)
            {
                await _userManager.AccessFailedAsync(user);
                if (await _userManager.IsLockedOutAsync(user))
                    return new LoginResult { Status = LoginStatus.TemporarilyLocked, LockoutEnd = user.LockoutEnd };

                return new LoginResult { Status = LoginStatus.InvalidCredentials };
            }

            await _userManager.ResetAccessFailedCountAsync(user);
            var roles = await _userManager.GetRolesAsync(user);

            return new LoginResult
            {
                Status = LoginStatus.Success,
                User = new AuthenticatedUser
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email ?? string.Empty,
                    RoleName = roles.FirstOrDefault() ?? "User"
                }
            };
        }
    }
}