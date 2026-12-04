using Project.Service.DTOs.Auth;

namespace Project.Service.Interfaces
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterDto dto);
        Task<LoginResult> LoginAsync(string email, string password);
    }
}