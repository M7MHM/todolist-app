using ToDoList.Dtos;
using ToDoList.Model;

namespace ToDoList.Repo
{
    public interface IUsersRepo
    {
        Task<IEnumerable<Users>> GetAllAsync();
        Task<Users?> GetByIdAsync(int id);
        Task<Users> AddAsync(Users user);
        Task UpdateAsync(Users user);
        Task DeleteAsync(Users user);
        Task<Users?> GetByEmailAsync(string email);
    }
}
