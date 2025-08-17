using TaskTracker.Shared.DTOs;
using TaskTracker.API.Models;

namespace TaskTracker.API.Services;

public interface ITaskService
{
    IEnumerable<TaskItem> GetTasks(int userId); // Получить задачи по айди пользователя
    TaskItem? CreateTask(TaskItem task); // Создать задачу
    TaskItem? UpdateTask(TaskItem task); // Обновить существующую задачу
    bool DeleteTask(TaskItem task); // Удалить задачу
}

