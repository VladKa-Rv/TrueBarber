using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TrueBarber.Data;
using TrueBarber.DTOs.AccountDTOs;
using TrueBarber.DTOs.UserDTOs;
using TrueBarber.Interfaces;
using TrueBarber.Services;

namespace TrueBarber.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IAuthService authService;
        public UserController(IAuthService _authService)
        {
            authService = _authService;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
           var users = await authService.GetAllUsers();
            return Ok(users);
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RegistrationDto registrationDto)
        {
            var users = await authService.RegisterAsync(registrationDto);

            if (!users.Succeeded)
            {
                return BadRequest(users.Errors);
            }
            return Ok("users registered successfully");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            var result = await authService.Login(dto);

            if (!result.Succeeded)
            {
                return Unauthorized(new
                {
                    Message = "Invalid email or password"
                });
            }

            return Ok(new
            {
                Message = "Login successful"
            });
        }


        [Authorize]
        [HttpPut]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized(new
                {
                    Message = "User not authenticated"
                });
            }

            var result = await authService.UpdateUser(userId, dto);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }
            return Ok("User updated successfully");
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized(new
                {
                    Message = "User not authenticated"
                });
            }

            var result = await authService.Logout(userId);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }
            return Ok("User logged out successfully");
        }
    }
}
