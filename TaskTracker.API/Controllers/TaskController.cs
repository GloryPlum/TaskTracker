using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskTracker.API.Data;
using TaskTracker.API.Models;
using TaskTracker.Shared.DTOs;

namespace TaskTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public TasksController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    // Получить задачи текущего пользователя
    [HttpGet]
    public IActionResult GetTasks()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var tasks = _context.Tasks.Where(t => t.UserId == userId).ToList();

        var taskDtos = _mapper.Map<List<TaskDto>>(tasks);
        return Ok(taskDtos);
    }

    // Создать задачу
    [HttpPost]
    public IActionResult CreateTask(TaskDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var task = _mapper.Map<TaskItem>(dto);
        task.UserId = userId;

        _context.Tasks.Add(task);
        _context.SaveChanges();

        return Ok(_mapper.Map<TaskDto>(task));
    }

    // Обновить задачу
    [HttpPut("{id}")]
    public IActionResult UpdateTask(int id, TaskDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var task = _context.Tasks.FirstOrDefault(t => t.Id == id && t.UserId == userId);

        if (task == null)
            return NotFound();

        _mapper.Map(dto, task);
        _context.SaveChanges();

        return Ok(_mapper.Map<TaskDto>(task));
    }

    // Удалить задачу (только Admin)
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult DeleteTask(int id)
    {
        var task = _context.Tasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
            return NotFound();

        _context.Tasks.Remove(task);
        _context.SaveChanges();
        return NoContent();
    }
}
