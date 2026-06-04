using AthenaUnionLibrary.ApiResponse;
using Identity.Application.Commands;
using Identity.Application.Dto.Input;
using Mediator.Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Authenticate([FromBody] LoginRequestDto dto)
        {
            var response = await mediator.Send(new UserAuthenticateCommand(dto));
            return response.AsResult();
        }
    }
}
