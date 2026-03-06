using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UserService.Data;
using UserService.Models;

namespace UserService.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly UserDbContext _context;

        public UserRepository(UserDbContext context)
        {
            _context = context;
        }

        public async Task<User> GetByIdAsync(long id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User> GetByUsernameAsync(string username)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<IEnumerable<User>> GetByRoleAsync(string role)
        {
            return await _context.Users.Where(u => u.Role == role).ToListAsync();
        }

        public async Task AddAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(long id)
        {
            var user = await GetByIdAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }

    public async Task<IEnumerable<User>> FilterAndSearchUsersAsync(string role, string search)
{
    var query =  _context.Users.AsQueryable();

    // Apply role filter
    if (!string.IsNullOrWhiteSpace(role))
    {
        query = query.Where(user => user.Role.ToLower() == role.ToLower());
    }

    // Apply search query to username, first name, or last name
    if (!string.IsNullOrWhiteSpace(search))
    {
        query = query.Where(user =>
            user.Username.ToLower().Contains(search.ToLower()) ||
            user.FirstName.ToLower().Contains(search.ToLower()) ||
            user.LastName.ToLower().Contains(search.ToLower()));
    }

    return await query.ToListAsync();
}

    }
}
