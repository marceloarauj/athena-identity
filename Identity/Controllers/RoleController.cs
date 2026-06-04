using AthenaUnionLibrary.ApiResponse;
using AthenaUnionLibrary.Authorization;
using Identity.Application.Commands;
using Identity.Application.Dto.Input;
using Mediator.Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        [AthenaPermission("CREATE_ROLE")]
        public async Task<IActionResult> CreateRole(CreateRoleDto dto)
        {
            var response = await mediator.Send(new CreateRoleCommand(dto));
            return response.AsResult();
        }

        [HttpPut("{id}")]
        [AthenaPermission("UPDATE_ROLE")]
        public IActionResult UpdateRole(int id)
        {
            throw new NotImplementedException();
        }
    }
}
