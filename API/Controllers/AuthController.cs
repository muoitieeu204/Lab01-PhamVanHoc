
using Lab01.API.Responses;
using Microsoft.AspNetCore.Mvc;
using PRN232.FUNewsManagementSystem.Service.DTOs;
using PRN232.FUNewsManagementSystem.Service.IServices;

namespace PRN232.FUNewsManagementSystem.API.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody]CreateSystemAccountDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "Invalid data"
                });
            }

            var response = await _authService.RegisterAsync(request);
            if (response == null)
            {
                return BadRequest(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "Email already exist"
                });
            }
            return Ok(new ApiResponse<RegisterResponseDTO>
            {
                IsSuccess = true,
                Message = response.Message,
                Data = response
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "Invalid data"
                });
            }
            var response = await _authService.LoginAsync(request);
            if(response == null)
            {
                return Unauthorized(new ApiResponse
                {
                    IsSuccess = false,
                    Message = "Invalid email or password"
                });
            }
            return Ok(new ApiResponse<LoginResponseDTO>
            {
                IsSuccess = true,
                Message = "Login successfully",
                Data = response
            });
        }
    }
}
