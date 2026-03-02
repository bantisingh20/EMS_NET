using API.DTOs;
using API.Interfaces;
using API.Models;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthRepository _authService;

        public AuthController(IAuthRepository authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {   
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponse<string>.Error("Invalid request"));

                if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                    return BadRequest(ApiResponse<string>.Error("Username and password are required"));

                var result = await _authService.LoginAsync(request);

                if (result == null)
                    return Unauthorized(ApiResponse<string>.Error("Invalid username or password"));

                return Ok(ApiResponse<string>.Success(result, "Login successful"));
            }
            catch (Exception ex)
            { 
                Console.Error.WriteLine($"Login controller error: {ex.Message}");
                 
                return StatusCode(500, ApiResponse<string>.Error("An unexpected server error occurred"));
            }
        }
    }
}
