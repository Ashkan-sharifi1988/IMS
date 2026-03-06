using System.Collections.Generic;
using System.Threading.Tasks;
using UserService.Dtos;

namespace UserService.Services
{
    public interface IUserService
    {
        Task RegisterAsync(CreateUserDto createUserDto); // Register a new user
        Task<string> LoginAsync(LoginDto loginDto); // Authenticate and return JWT token
        Task UpdateUserAsync(long id, UpdateUserDto updateUserDto, string requestingUserRole); // Update user data
        Task DeleteUserAsync(long id); // Delete a user
        Task<IEnumerable<UserDto>> GetAllUsersAsync(); // Get all users
        Task<UserDto> GetByIdAsync(long id); // Get a user by ID
        Task<IEnumerable<UserDto>> GetByRoleAsync(string role); // Get users by role

         Task<IEnumerable<UserDto>> FilterAndSearchUsersAsync(string role, string search);
    }
}
