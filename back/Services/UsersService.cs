using AutoMapper;
using ToDoList.Dtos;
using ToDoList.Model;
using ToDoList.Repo;

namespace ToDoList.Services
{
    public class UsersService : IUsersService
    {
        private readonly IUsersRepo _usersRepo;
        private readonly IMapper _mapper;
        private readonly JwtService _jwtService;

        public UsersService(IUsersRepo usersRepo, IMapper mapper, JwtService jwtService)
        {
            _usersRepo = usersRepo;
            _mapper = mapper;
            _jwtService = jwtService;
        }
        public async Task<UsersDto> Register(UsersDto dto)
        {
            var exists = await _usersRepo.GetByEmailAsync(dto.Email);
            if (exists != null)
                throw new Exception("Email already exists");

            var user = _mapper.Map<Users>(dto);

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.PasswordHash);

            var createdUser = await _usersRepo.AddAsync(user);

            return _mapper.Map<UsersDto>(createdUser);
        }
        public async Task<string?> Login(string email, string password)
        {
            var user = await _usersRepo.GetByEmailAsync(email);

            if (user == null) return null;

            var isValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
            if (!isValid) return null;

            return _jwtService.GenerateToken(user);
        }
        public async Task<IEnumerable<UsersDto>> GetAll()
        {
            var users = await _usersRepo.GetAllAsync();
            return _mapper.Map<IEnumerable<UsersDto>>(users);
        }
        public async Task<UsersDto?> GetById(int id)
        {
            var user = await _usersRepo.GetByIdAsync(id);
            if (user == null) return null;

            return _mapper.Map<UsersDto>(user);
        }
        public async Task<bool> Update(int id, UsersDto dto)
        {
            var user = await _usersRepo.GetByIdAsync(id);
            if (user == null) return false;

            _mapper.Map(dto, user);

            await _usersRepo.UpdateAsync(user);
            return true;
        }
        public async Task<bool> Delete(int id )
        {
            var user = await _usersRepo.GetByIdAsync(id);
            if (user == null) return false;

            await _usersRepo.DeleteAsync(user);
            return true;
        }

    }
}