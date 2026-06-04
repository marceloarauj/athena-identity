using AthenaUnionLibrary.ApiResponse;
using Identity.Application.Dto.Input;
using Identity.Application.Dto.Output;
using Mediator.Mediator;

namespace Identity.Application.Commands
{
    public record CreateRoleCommand(CreateRoleDto Dto) : IRequestMessage<AthenaApiResponse<CreateRoleResponseDto>>;
}
