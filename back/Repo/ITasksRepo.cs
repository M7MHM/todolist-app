using ToDoList.Dtos;
using ToDoList.Model;

namespace ToDoList.Repo
{
    public interface ITasksRepo
    {
        Task<IEnumerable<Tasks>> GetUserTasks(
                                        int userId,
                                        int page,
                                        int pageSize,
                                        TaskItemStatus? status
         );
        Task<Tasks?> GetByIdAsync(int id);
        Task<Tasks> AddAsync(Tasks task);
        Task UpdateAsync(Tasks task);
        Task DeleteAsync(Tasks task);
    }
}
