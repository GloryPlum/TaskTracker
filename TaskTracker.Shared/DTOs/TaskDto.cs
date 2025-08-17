using TaskTracker.Shared.Enums;

namespace TaskTracker.Shared.DTOs;

public class TaskDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public Task_Status Status { get; set; } = Task_Status.Pending;
    public int Priority { get; set; }
    public int UserId { get; set; }
}


