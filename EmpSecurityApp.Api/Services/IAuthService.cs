using EmpSecurityApp.Api.Dtos;

namespace EmpSecurityApp.Api.Services
{
    public interface IAuthService
    {
        Task<(bool Success, string Message, string UserId)> RegisterAsync(RegisterDto request);
        Task<(bool Success, string Message, string AccessToken, int ExpiresIn)> 
            LoginAsync(LoginDto request);


    }
}
