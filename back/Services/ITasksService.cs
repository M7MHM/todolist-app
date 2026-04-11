using ToDoList.Dtos;
using ToDoList.Model;

namespace ToDoList.Services
{
    public interface ITasksService
    {
        Task<IEnumerable<TasksDto>> GetUserTasks(
            int userId,
            int page,
            int pageSize,
            TaskItemStatus? status);
        Task<Tasks?> GetByIdForUser(int id, int userId);
        Task<TasksDto> Add(TasksDto dto , int userId);
        Task<bool> Update(int id,TasksDto dto , int userId);
        Task<bool> Delete(int id,int userId);
    }
}
