using Project.Core.Enums;

namespace Project.Service.DTOs.Auth
{
    public class LoginResult
    {
        public LoginStatus Status { get; set; }
        public AuthenticatedUser? User { get; set; }
        public DateTimeOffset? LockoutEnd { get; set; }
    }
}