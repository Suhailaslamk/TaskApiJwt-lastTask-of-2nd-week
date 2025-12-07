
namespace TaskApiJwt.DTOs
{
    public class RegisterDto
    {
        public string Username { get; set; } = default!;
        public string Password { get; set; } = default!;
        public string Role { get; set; } = "User"; 
    }
}