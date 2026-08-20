using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SecondService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GreetingController : ControllerBase
    {
        [HttpGet("GreetUsers")]
        public IActionResult GreetUsers()
        {
            return Ok("Hello from Greeting");
        }
    }

}
