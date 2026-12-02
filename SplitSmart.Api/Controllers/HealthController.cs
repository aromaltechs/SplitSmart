using Microsoft.AspNetCore.Mvc;

namespace SplitSmart.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]  //address
    public class HealthController : ControllerBase
    {
        [HttpGet]   //"bring me orders"
        public IActionResult Get()  //reply
        {
            return Ok(new { status = "SplitSmart API is running" });
        }
    }
}