namespace EmpSecurityApp.Api.Dtos
{
    public class AuthResponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public int ExpiresIn { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
