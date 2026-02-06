using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CustomerCallData.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class SecureDataController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetSecret()
        {
            return Ok("This is a protected endpoint.");
        }
    }

}
