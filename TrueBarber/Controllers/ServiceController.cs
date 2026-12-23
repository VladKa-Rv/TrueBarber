using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TrueBarber.DTOs.ServiceDto;
using TrueBarber.Interfaces;

namespace TrueBarber.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServiceController : ControllerBase
    {
        private readonly IServiceService _service;

        public ServiceController(IServiceService service) 
        {
            _service = service;
        }


        [Authorize]
        [HttpPost("{barbershopId:int}")]
        public async Task<IActionResult> CreateService([FromBody]CreateServiceDto serviceDto, int barbershopId) 
        {
            var userId = User.FindFirstValue(ClaimsIdentity.DefaultIssuer);
            if (userId == null)
            {
                return Unauthorized("User not uthorized");
            }
            var result = await _service.CreateService(serviceDto, barbershopId, userId);
            if (result == null)
            {
                return BadRequest("Service not created");
            }
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetServices()
        {
            var services = _service.GetServices();
            if (services == null)
            {
                return BadRequest("Services not found");
            }
            return Ok(services);
        }
    }
}
