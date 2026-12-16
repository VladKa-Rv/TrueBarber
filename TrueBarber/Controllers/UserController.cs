using Microsoft.AspNetCore.Mvc;

namespace TrueBarber.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetUser()
        {
            // Logic to retrieve user information
            return Ok(new
            {
                Id = 1,
                Name = "John Doe",
                Email = "john.doe@example.com",
            });
        }
    }
}
