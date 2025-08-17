using TaskTracker.API.Models;

namespace TaskTracker.API.Repositories;

public interface ITaskRepository
{
    IEnumerable<TaskItem> GetTasksByUser(int userId);
    TaskItem? GetTaskById(int taskId, int userId);
    TaskItem CreateTask(TaskItem task);
    TaskItem UpdateTask(TaskItem task);
    bool DeleteTask(TaskItem task);
}

