using System.Collections.Generic;
using System.Threading.Tasks;
using UserService.Models;

namespace UserService.Repositories
{
    public interface IUserRepository
    {
        Task<User> GetByIdAsync(long id); // Get a user by ID
        Task<User> GetByUsernameAsync(string username); // Get a user by username
        Task<IEnumerable<User>> GetAllUsersAsync(); // Get all users
        Task<IEnumerable<User>> GetByRoleAsync(string role); // Get users by role
        Task AddAsync(User user); // Add a new user
        Task UpdateAsync(User user); // Update an existing user
        Task DeleteAsync(long id); // Delete a user by ID
                Task<IEnumerable<User>> FilterAndSearchUsersAsync(string role, string search);
    }
}
