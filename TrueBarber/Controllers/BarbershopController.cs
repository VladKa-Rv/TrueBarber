using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TrueBarber.DTOs.Barbershop;
using TrueBarber.Interfaces;

namespace TrueBarber.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BarbershopController : ControllerBase
    {
        public readonly IBarbershopService _barbershopService;

        public BarbershopController(IBarbershopService barbershopService)
        {
            _barbershopService = barbershopService;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateBarbershop([FromBody] BarbershopRegistrationDTO barbershopDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized("User is not authenticated");
            }

            var barbershop = await _barbershopService.CreateBarbershopAsync(barbershopDto, userId);
            if (barbershop == null)
            {
                return BadRequest("Failed to create barbershop");
            }

            return Ok("Barbershop created successfully");
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBarbershops()
        {
            var barbershops = await _barbershopService.GetAllBarbershopsAsync();
            return Ok(barbershops);
        }

        [Authorize]
        [HttpGet("owner")]
        public async Task<IActionResult> GetBarbershopsByOwnerId()
        {
            var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (ownerId == null)
            {
                return Unauthorized("User is not authenticated");
            }

            var barbershops = await _barbershopService.GetBarbershopsByOwnerIdAsync(ownerId);
            return Ok(barbershops);
        }
    }
}
