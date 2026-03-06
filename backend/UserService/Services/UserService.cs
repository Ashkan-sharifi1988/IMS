using System;
using System.Threading.Tasks;
using BCrypt.Net;
using UserService.Dtos;

using UserService.Models;
using UserService.Repositories;
using UserService.Utils;


namespace UserService.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly JwtTokenGenerator _jwtTokenGenerator;

        public UserService(IUserRepository repository, JwtTokenGenerator jwtTokenGenerator)
        {
            _repository = repository;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task RegisterAsync(CreateUserDto createUserDto)
        {
            // Generate unique UserCode
            var userCode = $"{createUserDto.Role[0]}{new Random().Next(10000, 99999)}";

            // Hash password
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(createUserDto.Password);

            var user = new User
            {
                
                Username = createUserDto.Username,
                Email = createUserDto.Email,
                PasswordHash = hashedPassword,
                Role = createUserDto.Role,
                UserCode = userCode,
                FirstName = createUserDto.FirstName,
                LastName = createUserDto.LastName,
                BirthDate = createUserDto.BirthDate,
                Gender = createUserDto.Gender,
                BloodType = createUserDto.BloodType,
                PhoneNumber = createUserDto.PhoneNumber,
                Postcode = createUserDto.Postcode,
                Address = createUserDto.Address
            };

            await _repository.AddAsync(user);
        }

        public async Task<string> LoginAsync(LoginDto loginDto)
        {
            var user = await _repository.GetByUsernameAsync(loginDto.Username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Invalid credentials.");
            }

            // Generate JWT token
            return _jwtTokenGenerator.GenerateToken(user);
        }

        public async Task UpdateUserAsync(long id, UpdateUserDto updateUserDto, string requestingUserRole)
        {
            var user = await _repository.GetByIdAsync(id);

            if (user == null) throw new ArgumentException("User not found");

            if (requestingUserRole != "Admin" && user.Username != updateUserDto.Username)
                throw new UnauthorizedAccessException("You cannot change the username.");

            // Update only allowed fields
            user.Email = updateUserDto.Email;
            user.FirstName = updateUserDto.FirstName;
            user.LastName = updateUserDto.LastName;
            user.BirthDate = updateUserDto.BirthDate;
            user.Gender = updateUserDto.Gender;
            user.BloodType = updateUserDto.BloodType;
            user.PhoneNumber = updateUserDto.PhoneNumber;
            user.Postcode = updateUserDto.Postcode;
            user.Address = updateUserDto.Address;
            // Update password only if provided
            if (!string.IsNullOrEmpty(updateUserDto.Password))
            {
                     user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(updateUserDto.Password);
            }

            await _repository.UpdateAsync(user);
        }

        public async Task DeleteUserAsync(long id)
        {
            await _repository.DeleteAsync(id);
        }

 public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _repository.GetAllUsersAsync();
            return users.Select(MapToDto);
        }

        public async Task<UserDto> GetByIdAsync(long id)
        {
            var user = await _repository.GetByIdAsync(id);
            return user == null ? null : MapToDto(user);
        }

        public async Task<IEnumerable<UserDto>> GetByRoleAsync(string role)
        {
            var users = await _repository.GetByRoleAsync(role);
            return users.Select(MapToDto);
        }

        public async Task<UserDto> GetByUsernameAsync(string username)
        {
            var user = await _repository.GetByUsernameAsync(username);
            return user == null ? null : MapToDto(user);
        }

        private UserDto MapToDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                UserCode = user.UserCode,
                FirstName = user.FirstName,
                LastName = user.LastName,
                BirthDate = user.BirthDate,
                Gender = user.Gender,
                BloodType = user.BloodType,
                PhoneNumber = user.PhoneNumber,
                Postcode = user.Postcode,
                Address = user.Address
            };
        }

           public async Task<IEnumerable<UserDto>> FilterAndSearchUsersAsync(string role, string search)
        {
            var users = await _repository.FilterAndSearchUsersAsync(role, search);

            return users.Select(user => new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                FirstName = user.FirstName,
                LastName = user.LastName
            });
        }
        
    }
}
