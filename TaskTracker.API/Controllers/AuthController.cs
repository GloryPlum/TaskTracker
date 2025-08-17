using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskTracker.API.Models;
using TaskTracker.API.Services;
using TaskTracker.Shared.DTOs;

namespace TaskTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IMapper _mapper;

        public AuthController(IAuthService authService, IMapper mapper)
        {
            _authService = authService;
            _mapper = mapper;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            // Маппим DTO -> User (без пароля: его хэшует сервис)
            var user = _mapper.Map<User>(dto);

            try
            {
                await _authService.RegisterAsync(user, dto.Password);
                return Ok(new { message = "User registered" });
            }
            catch (Exception ex) when (ex.Message == "User already exists")
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] UserLoginDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            try
            {
                var token = await _authService.LoginAsync(dto.UserName, dto.Password);
                return Ok(new { token });
            }
            catch (Exception ex) when (ex.Message == "Invalid credentials")
            {
                return Unauthorized(new { message = ex.Message });
            }
        }
    }
}
