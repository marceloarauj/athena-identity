using Identity.Application.Applications;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController(AuthenticationApplication authentication) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Create()
        {
            await authentication.Teste();
            return Ok();
        }
    }
}
