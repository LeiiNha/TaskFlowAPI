using TaskFlowAPI.src.Domain.Entities;
using TaskFlowAPI.src.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace TaskFlowAPI.src.Application.Services
{
    public class TaskService
    {
        private readonly AppDBContext _context;
        public TaskService(AppDBContext context)
        {
            _context = context;
        }
        public async Task<List<TaskItem>> GetAllTasksAsync() => await _context.Tasks.ToListAsync();
        public async Task<TaskItem?> GetTaskByIdAsync(Guid id) => await _context.Tasks.FindAsync(id);
        public async Task<TaskItem> CreateTaskAsync(string title, string description)
        {
            var task = new TaskItem
            {
                ID = Guid.NewGuid(),
                Title = title,
                Description = description,
                CreatedAt = DateTime.UtcNow
            };
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task<TaskItem> CreateTaskAsync(TaskItem task)
        {
            task.ID = Guid.NewGuid();
            task.CreatedAt = DateTime.UtcNow;
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return task;
        }
        public async Task<bool> UpdateTaskAsync(TaskItem task)
        {
            var existingTask = await _context.Tasks.FindAsync(task.ID);
            if (existingTask == null) return false;
            existingTask.Title = task.Title;
            existingTask.Description = task.Description;
            existingTask.IsCompleted = task.IsCompleted;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteTaskAsync(Guid id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return false;
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
