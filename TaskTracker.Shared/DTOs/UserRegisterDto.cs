using TaskTracker.Shared.Enums;

namespace TaskTracker.Shared.DTOs
{
    public class UserRegisterDto
    {
        public string UserName { get; set; } = null!;
        public string Password { get; set; } = null!;

        public UserRole Role { get; set; } = UserRole.User;
    }
}
