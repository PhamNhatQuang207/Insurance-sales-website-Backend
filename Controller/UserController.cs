using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyInsuranceApi.Data;
using MyInsuranceApi.Models;
using BIC_be.Dtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
namespace BIC_be.Controller
{
    [Route("[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }
        [Authorize]
        [HttpPost("change-info/{id}")]
        public async Task<IActionResult> ChangeUserInfo(string id, [FromBody] UserInfoChange userInfoChange)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Convert string id to int
            if (!int.TryParse(id, out int userId))
            {
                return BadRequest("Invalid user ID format.");
            }

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return NotFound();
            }
            if (string.IsNullOrEmpty(userInfoChange.FullName) || string.IsNullOrEmpty(userInfoChange.Email) || string.IsNullOrEmpty(userInfoChange.Username) || string.IsNullOrEmpty(userInfoChange.NewPassword))
            {
                return BadRequest("All fields are required.");
            }
            if (await _context.Users.AnyAsync(u => u.Username == userInfoChange.Username && u.Id != userId))
            {
                return BadRequest("Username already exists.");
            }
            user.FullName = userInfoChange.FullName;
            user.Email = userInfoChange.Email;
            user.Username = userInfoChange.Username;
            user.PasswordHash = new PasswordHasher<User>().HashPassword(user, userInfoChange.NewPassword);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
