using Project.Service.DTOs.Auth;

namespace Project.Api.Security
{
    public interface IJwtTokenService
    {
        AuthResponseDto GenerateToken(AuthenticatedUser user);
    }
}