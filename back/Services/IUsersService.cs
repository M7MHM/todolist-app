using ToDoList.Dtos;
using ToDoList.Model;

namespace ToDoList.Services
{
    public interface IUsersService
    {
        Task<IEnumerable<UsersDto>> GetAll();
        Task<UsersDto?> GetById(int id);
        Task<bool> Update(int id, UsersDto dto);
        Task<bool> Delete(int id);
        Task<UsersDto> Register(UsersDto dto);
        Task<string?> Login(string email , string password); 
    }
}
