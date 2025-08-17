using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskTracker.API.Data;
using TaskTracker.API.Helpers;
using TaskTracker.API.Models;

namespace TaskTracker.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<User> _hasher = new();

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        public async Task RegisterAsync(User user, string password)
        {
            // проверка уникальности
            if (await _context.Users.AnyAsync(u => u.UserName == user.UserName))
                throw new Exception("User already exists");

            user.PasswordHash = _hasher.HashPassword(user, password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task<string> LoginAsync(string userName, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userName)
                ?? throw new Exception("Invalid credentials");

            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
            if (result != PasswordVerificationResult.Success)
                throw new Exception("Invalid credentials");

            return JwtTokenHelper.GenerateToken(user);
        }
    }
}
