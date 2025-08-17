using TaskTracker.Shared.Enums;
namespace TaskTracker.API.Models
{
    public class User
    {


        public int Id { get; set; } // Id пользователя
        public string UserName { get; set; } = null!; // Юзернейм
        public string PasswordHash { get; set; } = null!; // Hash пароля

        public UserRole Role { get; set; } = UserRole.User; // По умолчанию обычный пользователь
    }
}
