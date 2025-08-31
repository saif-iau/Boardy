using Microsoft.AspNetCore.Mvc;
using MyProject.Models;
using MyProject.Services;

namespace MyProject.Controllers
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

        [HttpPost("signup")]
        public async Task<IActionResult> Signup([FromBody] UserDto request)
        {
            var result = await _userService.SignupAsync(request.Username, request.Password);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserDto request)
        {
            var result = await _userService.LoginAsync(request.Username, request.Password);

            // Debug output
            Console.WriteLine($"🔍 Login result - Success: {result.Success}");
            Console.WriteLine($"🔍 Login result - Token: {result.Token}");
            Console.WriteLine($"🔍 Token length: {result.Token?.Length ?? 0}");

            return Ok(result);
        }

        [HttpGet("secure")]
        [Microsoft.AspNetCore.Authorization.Authorize]
        public IActionResult Secure()
        {
            return Ok("✅ You accessed a protected API!");
        }

        [HttpGet("debug-headers")]
        public IActionResult DebugHeaders()
        {
            Console.WriteLine("=== ALL REQUEST HEADERS ===");
            foreach (var header in Request.Headers)
            {
                Console.WriteLine($"{header.Key}: {header.Value}");
            }
            Console.WriteLine("=== END HEADERS ===");

            return Ok(
                new { headers = Request.Headers.ToDictionary(h => h.Key, h => h.Value.ToString()) }
            );
        }
    }

    public class UserDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
