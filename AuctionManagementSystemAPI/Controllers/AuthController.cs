using AuctionManagementSystemAPI.DTO;
using AuctionManagementSystemAPI.Models;
using global::AuctionManagementSystemAPI.DTO;
using global::AuctionManagementSystemAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace AuctionManagementSystemAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuctionDbContext _context;

        public AuthController(AuctionDbContext context)
        {
            _context = context;
        }

        // SIGNUP 
        [HttpPost("signup")]
        public async Task<IActionResult> Signup([FromBody] SignupDto model)
        {
            // Username validation
            if (model.Username.Length <= 8)
                return BadRequest("Username must be more than 8 characters.");

            // Password validation
            if (model.Password.Length <= 6 ||
               !char.IsUpper(model.Password[0]) ||
               !model.Password.Any(char.IsDigit))
                return BadRequest("Password must start with uppercase, be longer than 6 and contain a number.");

            // Email validation
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(model.Email, emailPattern))
                return BadRequest("Invalid email format.");

            // Contact validation
            string contactPattern = @"^[987]\d{9}$";
            if (!Regex.IsMatch(model.ContactNumber, contactPattern))
                return BadRequest("Contact must start with 9, 8, or 7 and be 10 digits.");

            if (string.IsNullOrWhiteSpace(model.Address))
                return BadRequest("Address cannot be empty.");

            // User exists?
            bool exists = await _context.Users
                .AnyAsync(u => u.Username == model.Username || u.Email == model.Email);

            if (exists)
                return BadRequest("Username or Email already exists.");

            // Create new User
            var user = new User
            {
                Username = model.Username,
                Email = model.Email,
                Password = model.Password,     // ❗ Make hashed in future
                ContactNumber = model.ContactNumber,
                Address = model.Address,
                Role = "USER",
                UserStatus = "ACTIVE"
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            return Ok("Signup Successful!");
        }

        //  LOGIN 
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            if (model.Username.Length <= 8)
                return BadRequest("Username must be more than 8 characters.");

            if (model.Password.Length <= 6 ||
                !char.IsUpper(model.Password[0]) ||
                !model.Password.Any(char.IsDigit))
                return BadRequest("Invalid password format.");

            var user = await _context.Users
                 .FirstOrDefaultAsync(u =>
                     u.Username == model.Username &&
                     u.Password == model.Password);

            if (user == null)
                return Unauthorized("Invalid username or password.");

            if (!user.UserStatus.Equals("ACTIVE", StringComparison.OrdinalIgnoreCase))
                return BadRequest("User is not active.");

            return Ok(new
            {
                Message = "Login Successful",
                UserID = user.UserID,
                Role = user.Role.Trim().ToUpper()
            });
        }
    }
}
