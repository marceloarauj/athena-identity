using AthenaUnionLibrary.ApiResponse;
using Identity.Application.Commands;
using Identity.Application.Dto.Input;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegisterController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> RegisterUser([FromBody] UserRegisterDto dto)
        {
            var response = await mediator.Send(new UserRegisterCommand(dto));
            return response.AsResult();
        }

    }
}
