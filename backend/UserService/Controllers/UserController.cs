using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using UserService.Dtos;
using UserService.Services;

namespace UserService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(CreateUserDto createUserDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Returns validation errors
            }

            await _userService.RegisterAsync(createUserDto);
            return Ok("User registered successfully.");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var token = await _userService.LoginAsync(loginDto);
            return Ok(new { Token = token });
        }

        [Authorize]
        [HttpPut("{id:long}")]
        public async Task<IActionResult> UpdateUser(long id, UpdateUserDto updateUserDto)
        {
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            await _userService.UpdateUserAsync(id, updateUserDto, userRole);
            return Ok("User updated successfully.");
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteUser(long id)
        {
            await _userService.DeleteUserAsync(id);
            return Ok("User deleted successfully.");
        }

        [Authorize]
        [HttpGet("GetAll")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        //[Authorize]
        [HttpGet("{id:long}")]
        public async Task<ActionResult<UserDto>> GetUserById(long id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null)
            {
                return NotFound("User not found.");
            }

            return Ok(user);
        }

        [Authorize]
        [HttpGet("role/{role}")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetUsersByRole(string role)
        {
            var users = await _userService.GetByRoleAsync(role);
            if (users == null)
            {
                return NotFound($"No users found with role: {role}");
            }

            return Ok(users);
        }
[Authorize]
            [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<UserDto>>> FilterAndSearchUsers([FromQuery] string role, [FromQuery] string search)
        {
            var users = await _userService.FilterAndSearchUsersAsync(role, search);
            return Ok(users);
        }
    }
}
