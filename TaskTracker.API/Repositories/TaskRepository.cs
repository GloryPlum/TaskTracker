using TaskTracker.API.Data;
using TaskTracker.API.Models;

namespace TaskTracker.API.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _context;

    public TaskRepository(AppDbContext context)
    {
        _context = context;
    }

    public IEnumerable<TaskItem> GetTasksByUser(int userId)
    {
        return _context.Tasks.Where(t => t.UserId == userId).ToList();
    }

    public TaskItem? GetTaskById(int taskId, int userId)
    {
        return _context.Tasks.FirstOrDefault(t => t.Id == taskId && t.UserId == userId);
    }

    public TaskItem CreateTask(TaskItem task)
    {
        _context.Tasks.Add(task);
        _context.SaveChanges();
        return task;
    }

    public TaskItem UpdateTask(TaskItem task)
    {
        _context.Tasks.Update(task);
        _context.SaveChanges();
        return task;
    }

    public bool DeleteTask(TaskItem task)
    {
        _context.Tasks.Remove(task);
        _context.SaveChanges();
        return true;
    }
}

