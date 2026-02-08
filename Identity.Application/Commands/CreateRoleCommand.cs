using AthenaUnionLibrary.ApiResponse;
using Identity.Application.Dto.Input;
using Identity.Application.Dto.Output;
using MediatR;

namespace Identity.Application.Commands
{
    public record CreateRoleCommand(CreateRoleDto Dto) : IRequest<AthenaApiResponse<CreateRoleResponseDto>>;
}
