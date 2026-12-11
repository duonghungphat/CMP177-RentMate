using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Project.Core.Interfaces.Persistence;
using Project.Core.Models;

namespace Project.Data.Seed
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            if (EF.IsDesignTime)
                return;

            using var scope = serviceProvider.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            string[] roles = ["Admin", "User"];
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var roleResult = await roleManager.CreateAsync(new IdentityRole(role));
                    if (!roleResult.Succeeded)
                    {
                        var errors = string.Join("; ", roleResult.Errors.Select(e => e.Description));
                        throw new InvalidOperationException($"Không thể tạo role '{role}': {errors}");
                    }
                }
            }

            // Chỉ tạo dữ liệu mẫu khi database chưa có tài khoản nào
            if (await userManager.Users.AnyAsync())
                return;

            var seedUsers = new (ApplicationUser User, string Password, string Role)[]
            {
                (
                    new ApplicationUser
                    {
                        FullName = "Quản trị viên RentMate",
                        Email = "admin@rentmate.vn",
                        UserName = "admin@rentmate.vn",
                        PhoneNumber = "0901000001",
                        EmailConfirmed = true,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    "Admin@123",
                    "Admin"
                ),
                (
                    new ApplicationUser
                    {
                        FullName = "Nguyễn Văn An",
                        Email = "user1@rentmate.vn",
                        UserName = "user1@rentmate.vn",
                        PhoneNumber = "0901000002",
                        EmailConfirmed = true,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    "User@123",
                    "User"
                ),
                (
                    new ApplicationUser
                    {
                        FullName = "Trần Thị Bình",
                        Email = "user2@rentmate.vn",
                        UserName = "user2@rentmate.vn",
                        PhoneNumber = "0901000003",
                        EmailConfirmed = true,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    "User@123",
                    "User"
                )
            };

            await unitOfWork.BeginTransactionAsync();
            try
            {
                foreach (var (user, password, role) in seedUsers)
                {
                    var createResult = await userManager.CreateAsync(user, password);
                    if (!createResult.Succeeded)
                    {
                        var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
                        throw new InvalidOperationException($"Không thể tạo tài khoản mẫu '{user.Email}': {errors}");
                    }

                    var addRoleResult = await userManager.AddToRoleAsync(user, role);
                    if (!addRoleResult.Succeeded)
                    {
                        var errors = string.Join("; ", addRoleResult.Errors.Select(e => e.Description));
                        throw new InvalidOperationException($"Không thể gán role '{role}' cho '{user.Email}': {errors}");
                    }
                }

                await unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }
    }
}
