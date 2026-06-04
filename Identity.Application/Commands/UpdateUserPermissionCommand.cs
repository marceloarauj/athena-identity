using AthenaUnionLibrary.ApiResponse;
using Mediator.Mediator;

namespace Identity.Application.Commands
{
    public record UpdateUserPermissionCommand(Guid UserId, string Code, bool IsGranted)
        : IRequestMessage<AthenaApiResponse<object>>;
}
