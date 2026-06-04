using AthenaUnionLibrary.ApiResponse;
using Identity.Application.Commands;
using Mediator.Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;

namespace Identity.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProfileController(IMediator mediator) : ControllerBase
    {
        [HttpGet("permissions")]
        public async Task<IActionResult> GetPermissions()
        {
            var userId = GetUserId();
            if (userId is null) return BadRequest("Invalid token: missing sub claim");

            var response = await mediator.Send(new GetUserPermissionsCommand(userId.Value));
            return response.AsResult();
        }

        [HttpPut("permissions/{code}/grant")]
        public async Task<IActionResult> GrantPermission(string code)
        {
            var userId = GetUserId();
            if (userId is null) return BadRequest("Invalid token: missing sub claim");

            var response = await mediator.Send(new UpdateUserPermissionCommand(userId.Value, code, IsGranted: true));
            return response.AsResult();
        }

        [HttpPut("permissions/{code}/revoke")]
        public async Task<IActionResult> RevokePermission(string code)
        {
            var userId = GetUserId();
            if (userId is null) return BadRequest("Invalid token: missing sub claim");

            var response = await mediator.Send(new UpdateUserPermissionCommand(userId.Value, code, IsGranted: false));
            return response.AsResult();
        }

        private Guid? GetUserId()
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            return Guid.TryParse(sub, out var id) ? id : null;
        }
    }
}
