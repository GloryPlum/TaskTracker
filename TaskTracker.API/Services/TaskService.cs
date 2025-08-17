using AutoMapper;
using TaskTracker.Shared.DTOs;
using TaskTracker.API.Models;
using TaskTracker.API.Repositories;

namespace TaskTracker.API.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;

    public TaskService(ITaskRepository repository, IMapper mapper)
    {
        _repository = repository;
    }

    public IEnumerable<TaskItem> GetTasks(int userId)
    {
        return _repository.GetTasksByUser(userId);
    }

    public TaskItem? CreateTask(TaskItem task)
    {
        _repository.CreateTask(task);
        return task;
    }

    public TaskItem? UpdateTask(TaskItem task)
    {
        return _repository.UpdateTask(task);
    }

    public bool DeleteTask(TaskItem task)
    {
        return _repository.DeleteTask(task);
    }
}

