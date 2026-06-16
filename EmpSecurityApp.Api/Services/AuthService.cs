using EmpSecurityApp.Api.Dtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EmpSecurityApp.Api.Services
{
    public class AuthService(UserManager<IdentityUser> userManager,IConfiguration config) : IAuthService
    {
        private async Task<string> GenerateTokenAsync(IdentityUser user)
        {
            var jwtSetting = config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSetting["Key"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var roles = await userManager.GetRolesAsync(user);
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub,user.Id),
                new Claim(JwtRegisteredClaimNames.Email,user.Email),
                new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier,user.Id)
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            var expirationMinutes = int.Parse(jwtSetting["AccessTokenExpirationMinutes"]!);

            var token = new JwtSecurityToken(
                issuer: jwtSetting["Issuer"],
                audience: jwtSetting["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
                signingCredentials: credentials

                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        public async Task<(bool Success, string Message, string AccessToken, int ExpiresIn)> LoginAsync(LoginDto request)
        {
            var user=await userManager.FindByEmailAsync(request.Email);
            if(user is null)
            {
                return (false, "Invalid Credentials", string.Empty, 0);
            }
            var passwordValid = await userManager.CheckPasswordAsync(user, request.Password);
            if (!passwordValid)
            {
                return (false,"Invalid email or password",string.Empty, 0);
            }

            var token =await GenerateTokenAsync(user);
            var expirationMinutes = int.Parse(config.GetSection("Jwt")["AccessTokenExpirationMinutes"]!);
            return (true, "Login Successfull", token, expirationMinutes);
        }

        public async Task<(bool Success, string Message, string UserId)> RegisterAsync(RegisterDto request)
        {
            if(request.Password != request.ConfirmPassword)
            {
                return (false, "Passwords do not match", string.Empty);

            }
            if(request.Role!="User" && request.Role != "Admin")
            {
                return (false, "Invalid Role", string.Empty);
            }
            var user = new IdentityUser
            {
                UserName=request.Email,
                Email=request.Email

            };
            var result = await userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(",", result.Errors.Select(e => e.Description));
                return (false, errors,string.Empty);
            }
            await userManager.AddToRoleAsync(user, request.Role);
            return (true, "User Registered successfully", user.Id);
        }

        
    }
}
