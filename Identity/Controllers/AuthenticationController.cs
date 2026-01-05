using AthenaUnionLibrary.ApiResponse;
using Identity.Application.Applications;
using Identity.Application.Dto.Input;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController(AuthenticationApplication authentication) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Authenticate([FromBody] LoginRequestDto dto)
        {
            var response = await authentication.Authenticate(dto);
            return response.AsResult();
        }
    }
}
