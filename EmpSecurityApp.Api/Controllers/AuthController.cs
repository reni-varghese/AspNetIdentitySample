using EmpSecurityApp.Api.Dtos;
using EmpSecurityApp.Api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmpSecurityApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService service) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto request)
        {
            var (success, message, userId) = await service.RegisterAsync(request);
            if (!success)
            {
                return BadRequest(new { message });
            }
            return Ok(new {message, userId});

        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto request)
        {
            var (success,message,token,expiresIn)=await service.LoginAsync(request);
            if (!success)
            {
                return Unauthorized(new { message });
            }
            return Ok(new AuthResponse { 
                AccessToken= token,
                ExpiresIn= expiresIn,
                Message= message
            
            });
        }

    }
}
