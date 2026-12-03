using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SplitSmart.Api.Data;
using SplitSmart.Api.DTOs;
using SplitSmart.Api.Models;

namespace SplitSmart.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;

        public AuthController(AppDbContext db)
        {
            _db = db;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request) //ASP.NET Core converts the JSON into the DTO, and validates it first
        {
            var email = request.Email.Trim().ToLowerInvariant();

            var emailTaken = await _db.Users.AnyAsync(u => u.Email == email); //"Does anyone already have this email?"
            if (emailTaken)
            {
                return Conflict(new { message = "An account with this email already exists." });
            }

            var user = new User
            {
                Name = request.Name.Trim(),
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };

            _db.Users.Add(user);   //Puts the new user in "to be filed" tray. Nothing is saved yet
            await _db.SaveChangesAsync();  //Now files it: EF Core writes the SQL INSERT

            var response = new UserResponse
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            };

            return StatusCode(StatusCodes.Status201Created, response);
        }
    }
}