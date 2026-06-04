using AthenaUnionLibrary.ApiResponse;
using Identity.Application.Dto.Output;
using Mediator.Mediator;

namespace Identity.Application.Commands
{
    public record GetUserPermissionsCommand(Guid UserId) : IRequestMessage<AthenaApiResponse<List<UserPermissionResponseDto>>>;
}
