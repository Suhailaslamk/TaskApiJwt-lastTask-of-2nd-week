using TaskApiJwt.Models;

namespace TaskApiJwt.Services
{
    public interface IAuthService
    {
        User? ValidateUser(string username, string password);
        User? GetUser(string username);
        User CreateUser(string username, string password, string role);
    }
}