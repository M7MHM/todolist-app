using Microsoft.EntityFrameworkCore;
using ToDoList.Data;
using ToDoList.Dtos;
using ToDoList.Model;

namespace ToDoList.Repo
{
    public class TasksRepo : ITasksRepo
    {
        private readonly AppDbContext _context;
        public TasksRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Tasks> AddAsync(Tasks task)
        {
          await  _context.Tasks.AddAsync(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task DeleteAsync(Tasks task)
        {
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Tasks>> GetUserTasks(
            int userId,
            int page,
            int pageSize,
            TaskItemStatus? status)
        {
            var query = _context.Tasks.Where(t => t.UserId == userId);

            if (status.HasValue)
                query = query.Where(t => t.Status == status);

            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Tasks?> GetByIdAsync(int id)
        {
            return await _context.Tasks.FindAsync(id);
        }

        public async Task UpdateAsync(Tasks task)
        {
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
        }
    }
}

