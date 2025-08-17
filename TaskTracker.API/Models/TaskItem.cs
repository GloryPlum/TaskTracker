using TaskTracker.Shared.Enums;
namespace TaskTracker.API.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }

        public Task_Status Status { get; set; } = Task_Status.Pending;

        public int Priority { get; set; } = 1; // 1=низкий, 2=средний, 3=высокий

        // Связь с пользователем
        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}
