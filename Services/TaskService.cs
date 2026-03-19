using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;
using TaskManager.Api.DTOs;
using TaskManager.Api.Models;

namespace TaskManager.Api.Services
{
    public class TaskService : ITaskService
    {
        private readonly TaskDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<TaskService> _logger;

        public TaskService(TaskDbContext context, IMapper mapper, ILogger<TaskService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<TaskDto>> GetAllTasksAsync(int pageNumber, int pageSize)
        {
            _logger.LogInformation("Getting all tasks with pagination: Page {PageNumber}, Size {PageSize}", pageNumber, pageSize);
            
            var tasks = await _context.Tasks
                .OrderByDescending(t => t.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return _mapper.Map<IEnumerable<TaskDto>>(tasks);
        }

        public async Task<TaskDto?> GetTaskByIdAsync(int id)
        {
            _logger.LogInformation("Getting task by ID: {Id}", id);
            
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return null;

            return _mapper.Map<TaskDto>(task);
        }

        public async Task<TaskDto> CreateTaskAsync(CreateTaskDto createTaskDto)
        {
            _logger.LogInformation("Creating a new task with title: {Title}", createTaskDto.Title);
            
            var task = _mapper.Map<TaskItem>(createTaskDto);
            task.CreatedAt = DateTime.UtcNow;

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            return _mapper.Map<TaskDto>(task);
        }

        public async Task<bool> UpdateTaskAsync(int id, UpdateTaskDto updateTaskDto)
        {
            _logger.LogInformation("Updating task with ID: {Id}", id);
            
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return false;

            _mapper.Map(updateTaskDto, task);
            
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
            
            return true;
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            _logger.LogInformation("Deleting task with ID: {Id}", id);
            
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return false;

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            
            return true;
        }
    }
}
