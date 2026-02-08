using AthenaUnionLibrary.ApiResponse;
using Identity.Application.Commands;
using Identity.Application.Dto.Input;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Identity.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateRole(CreateRoleDto dto)
        {
            var response = await mediator.Send(new CreateRoleCommand(dto));
            return response.AsResult();
        }

        [HttpPut("{id}")]
        public IActionResult UpdateRole(int id)
        {
            throw new NotImplementedException();
        }
    }
}
