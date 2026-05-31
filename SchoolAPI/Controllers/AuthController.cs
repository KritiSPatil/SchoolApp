using Microsoft.AspNetCore.Mvc;
using SchoolAPI.DAL;
using SchoolAPI.Models;
using SchoolAPI.Services;

namespace SchoolAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthRepository _authRepo;
        private readonly JwtService _jwtService;

        public AuthController(IAuthRepository authRepo, JwtService jwtService)
        {
            _authRepo = authRepo;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var existing = await _authRepo.GetUserByEmailAsync(request.Email);
            if (existing != null)
                return BadRequest(new { message = "Email already registered." });

            var user = new User
            {
                Name = request.Name,
                DOB = request.DOB,
                Designation = request.Designation,
                Email = request.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };

            await _authRepo.RegisterAsync(user);
            return Ok(new { message = "Registration successful." });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _authRepo.GetUserByEmailAsync(request.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
                return Unauthorized(new { message = "Invalid credentials." });

            var token = _jwtService.GenerateToken(user);
            return Ok(new { token, role = user.Designation, name = user.Name });
        }
    }
}