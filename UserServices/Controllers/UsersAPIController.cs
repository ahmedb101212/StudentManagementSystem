using StudentManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;


namespace StudentManagementSystem.Controllers.API
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersAPIController : ControllerBase
    {
        private readonly UserDbContext _context;

        public UsersAPIController(UserDbContext context)
        {
            _context = context;
        }

        // Test API
        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok("API is working fine!");
        }

        // GET: api/usersapi
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.Users.ToListAsync();
            return Ok(users);
        }

        // GET: api/usersapi/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound("User not found.");
            return Ok(user);
        }

        // POST: api/usersapi/signup
        [HttpPost("signup")]
        public async Task<IActionResult> SignUp([FromBody] User user)
        {
            if (await _context.Users.AnyAsync(u => u.UserName == user.UserName))
                return BadRequest("Username already exists.");

            user.Role = string.IsNullOrEmpty(user.Role) ? "Student" : user.Role;
            user.LastLogin = DateTime.Now;
            user.IsLocked = false;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok("Signup successful.");
        }

        // POST: api/usersapi/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Login login)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UserName == login.Username && u.PasswordHash == login.Password);

            if (user == null || user.IsLocked)
                return Unauthorized("Invalid username or password.");

            user.LastLogin = DateTime.Now;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Login successful",
                userId = user.Id,
                username = user.UserName,
                role = user.Role
            });
        }

        // PUT: api/usersapi/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] User updatedUser)
        {
            if (id != updatedUser.Id) return BadRequest("ID mismatch.");

            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound("User not found.");

            user.UserName = updatedUser.UserName;
            user.PasswordHash = updatedUser.PasswordHash;
            user.Role = updatedUser.Role;
            user.IsLocked = updatedUser.IsLocked;

            await _context.SaveChangesAsync();
            return Ok("User updated successfully.");
        }

        // DELETE: api/usersapi/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound("User not found.");

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return Ok("User deleted successfully.");
        }
    }
}
