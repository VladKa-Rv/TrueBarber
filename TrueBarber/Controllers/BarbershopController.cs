using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TrueBarber.DTOs.Barbershop;
using TrueBarber.Interfaces;

namespace TrueBarber.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class BarbershopController : ControllerBase
    {
        private readonly IBarbershopService _barbershopService;

        public BarbershopController(IBarbershopService barbershopService)
        {
            _barbershopService = barbershopService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateBarbershop([FromBody] BarbershopRegistrationDTO barbershopDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized("User is not authenticated");
            }

            var barbershop = await _barbershopService.CreateBarbershopAsync(barbershopDto, userId);

            return Ok("Barbershop created successfully");
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAllBarbershops()
        {
            var barbershops = await _barbershopService.GetAllBarbershopsAsync();
            return Ok(barbershops);
        }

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


        [HttpGet("{id}")]
        public async Task<IActionResult> GetBarbershopById(int id)
        {
            var barbershop = await _barbershopService.GetBarbershopByIdAsync(id);
            if (barbershop == null)
            {
                return NotFound("Barbershop not found");
            } 
            return Ok(barbershop);
        }

        [HttpPatch("{id:int}")]
        public async Task<IActionResult> UpdateBarbershop(int id, [FromBody] BarbershopUpdateDto barbershopDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized("User is not authenticated");
            }
            var updatedBarbershop = await _barbershopService.UpdateBarbershopAsync(id, barbershopDto, userId);
            if (updatedBarbershop == null)
            {
                return NotFound("Barbershop not found");
            }
            return Ok("Barbershop updated successfully");
        }

        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateBarbershopStatus(int id, [FromBody] BarbershopStatusDto barbershopStatusDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized("User is not authenticated");
            }
            var result = await _barbershopService.UpdateBarbershopStatusAsync(id, barbershopStatusDto, userId);
            if (!result)
            {
                return NotFound("Barbershop not found or you are not the owner");
            }
            return Ok("Barbershop status updated successfully");
        }
    }
}
