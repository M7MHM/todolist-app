using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ToDoList.Dtos;
using ToDoList.Model;
using ToDoList.Services;

namespace ToDoList.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITasksService _tasksService;
        public TasksController(ITasksService tasksService)
        {
            _tasksService = tasksService;
        }
        private int GetUserId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        }
        [HttpGet]
        public async Task<IActionResult> GetMyTasks(
            int page = 1,
            int pageSize = 10,
            TaskItemStatus? status = null)
        {
            var userId = GetUserId();

            var tasks = await _tasksService.GetUserTasks(userId, page, pageSize, status);

            return Ok(tasks);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = GetUserId();

            var task = await _tasksService.GetByIdForUser(id, userId);
            if (task == null) return NotFound();

            return Ok(task);
        }
            [HttpPost]
        public async Task<IActionResult> Create(TasksDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var userId = GetUserId();
            var add = await _tasksService.Add(dto , userId);

            return Ok(add);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TasksDto dto)
        {
            var userId = GetUserId();

            var updated = await _tasksService.Update(id, dto, userId);

            if (!updated)
                return NotFound(new { message = "Task not found or not yours" });

            return Ok(new { message = "Updated successfully" });

        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetUserId();

            var deleted = await _tasksService.Delete(id, userId);

            if (!deleted)
                return Forbid();

            return NoContent();
        }
    
    }
}
