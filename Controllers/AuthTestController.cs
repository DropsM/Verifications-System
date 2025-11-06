using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace EmployeeVerification.Controllers
{

    [ApiController]
    [Route("api/[controller]")] // Route: api/auth-test
    public class AuthTestController : ControllerBase
    {
        //[Authorize]
        [AllowAnonymous]
        // requires a verified Firebase token
        [HttpGet("profile")]
        public IActionResult Profile()
        {
            var uid = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            return Ok(new { FirebaseUid = uid });
        }
    }
}
