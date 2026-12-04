using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.Api.Security;
using Project.Core.Enums;
using Project.Service.DTOs.Auth;
using Project.Service.Interfaces;

namespace Project.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IJwtTokenService _jwtTokenService;

        public AuthController(IAuthService authService, IJwtTokenService jwtTokenService)
        {
            _authService = authService;
            _jwtTokenService = jwtTokenService;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            try
            {
                await _authService.RegisterAsync(dto);
                return Ok(new { message = "Đăng ký thành công. Vui lòng đăng nhập." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto.Email, dto.Password);

            if (result.Status == LoginStatus.Success && result.User != null)
                return Ok(_jwtTokenService.GenerateToken(result.User));

            if (result.Status == LoginStatus.TemporarilyLocked)
                return Unauthorized("Bạn nhập sai quá nhiều lần. Vui lòng thử lại sau 5 phút.");

            if (result.Status == LoginStatus.InActive)
                return Unauthorized("Tài khoản đã bị khóa.");

            return Unauthorized("Email hoặc mật khẩu không đúng.");
        }
    }
}