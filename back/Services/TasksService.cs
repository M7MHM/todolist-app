using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using ToDoList.Dtos;
using ToDoList.Mapping;
using ToDoList.Model;
using ToDoList.Repo;

namespace ToDoList.Services
{
    public class TasksService : ITasksService
    {
        private readonly ITasksRepo _taskRepo;
        private readonly IMapper _mapper;
        public TasksService(ITasksRepo tasksRepo , IMapper mapper)
        {
            _taskRepo = tasksRepo;
            _mapper = mapper;
        }
        public async Task<TasksDto> Add(TasksDto dto ,int userId)
        {
            var tasksEntity = _mapper.Map<Tasks>(dto);
            tasksEntity.UserId = userId;

            var add = await _taskRepo.AddAsync(tasksEntity);

            return _mapper.Map<TasksDto>(add);
        }

        public async Task<bool> Delete(int id , int userId)
        {
            var find = await _taskRepo.GetByIdAsync(id);
            if (find == null || find.UserId != userId) return false;

            await _taskRepo.DeleteAsync(find);
            return true;

        }

        public async Task<IEnumerable<TasksDto>> GetUserTasks(
            int userId,
            int page,
            int pageSize,
            TaskItemStatus? status)
        {
            var tasks = await _taskRepo.GetUserTasks(userId, page, pageSize, status);
            return _mapper.Map<IEnumerable<TasksDto>>(tasks);
        }

        public async Task<Tasks?> GetByIdForUser(int id, int userId)
        {
            var task = await _taskRepo.GetByIdAsync(id);

            if (task == null || task.UserId != userId)
                return null;

            return task;
        }

        public async Task<bool> Update(int id, TasksDto dto , int userId)
        {
            var find = await _taskRepo.GetByIdAsync(id);
            if (find == null || find.UserId != userId) return false;

            _mapper.Map(dto,find);

            await _taskRepo.UpdateAsync(find);
            return true;
        }
    }
}
