using Microsoft.EntityFrameworkCore;
using ToDoList.Data;
using ToDoList.Model;

namespace ToDoList.Repo
{
    public class UsersRepo : IUsersRepo
    {
        private readonly AppDbContext _context;
        public UsersRepo(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Users> AddAsync(Users user)
        {
          await  _context.Users.AddAsync(user);
          await  _context.SaveChangesAsync();
            return user; 
        }

        public  async Task DeleteAsync(Users user)
        {
             _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Users>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<Users?> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<Users?> GetByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task UpdateAsync(Users user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
    }
}
