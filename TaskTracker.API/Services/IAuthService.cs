using TaskTracker.API.Models;

namespace TaskTracker.API.Services
{
    public interface IAuthService
    {
        Task RegisterAsync(User user, string password);
        Task<string> LoginAsync(string userName, string password);
    }
}
