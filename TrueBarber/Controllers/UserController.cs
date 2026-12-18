using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TrueBarber.Data;
using TrueBarber.DTOs;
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
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDto)
        {
            var user = await authService.Login(loginDto);
            if (user == null)
            {
                return Unauthorized("Invalid email or password.");
            }
            return Ok(user);
        }
    }
}
