using Microsoft.AspNetCore.Mvc;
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

        [HttpPost("int:{id}")]
        public async Task<IActionResult> CreateService([FromBody]CreateServiceDto serviceDto, int id) 
        {
            var result = await _service.CreateService(serviceDto, id);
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
