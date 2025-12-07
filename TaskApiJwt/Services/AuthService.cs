using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Options;
using TaskApiJwt.Helpers;
using TaskApiJwt.Models;

namespace TaskApiJwt.Services
{
    public class AuthService : IAuthService
    {
        
        private readonly List<User> _users = new();

        public AuthService()
        {
            var admin = new User
            {
                Username = "admin",
                PasswordHash = SimpleHasher.Hash("admin123"),
                Role = "Admin"
            };
            _users.Add(admin);

            _users.Add(new User
            {
                Username = "user",
                PasswordHash = SimpleHasher.Hash("user123"),
                Role = "User"
            });
        }

        public User? ValidateUser(string username, string password)
        {
            var user = _users.FirstOrDefault(u => u.Username == username);
            if (user == null) return null;
            return SimpleHasher.Verify(password, user.PasswordHash) ? user : null;
        }

        public User? GetUser(string username) => _users.FirstOrDefault(u => u.Username == username);

        public User CreateUser(string username, string password, string role)
        {
            var user = new User
            {
                Username = username,
                PasswordHash = SimpleHasher.Hash(password),
                Role = role
            };
            _users.Add(user);
            return user;
        }
    }
}