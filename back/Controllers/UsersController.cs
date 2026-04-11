using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using ToDoList.Dtos;
using ToDoList.Services;

namespace ToDoList.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUsersService _usersService;
        public UsersController(IUsersService usersService)
        {
            _usersService = usersService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _usersService.GetAll());
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _usersService.GetById(id));
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UsersDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            if (id != userId)  return Forbid();

            var updated = await _usersService.Update(id, dto);

            if (!updated)
                return NotFound(new { message = "User not found" });

            return Ok(new { message = "User updated successfully" });
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            if (id != userId) return Forbid();

            var deleted = await _usersService.Delete(id);

            if (!deleted)
                return NotFound(new { message = "User not found" });

            return NoContent();
        }
    }
}
