using AthenaUnionLibrary.ApiResponse;
using Identity.Application.Dto.Input;
using Identity.Application.Dto.Output;
using Mediator.Mediator;

namespace Identity.Application.Commands
{
    public record RegisterAdminUserCommand(RegisterAdminUserDto Dto) : IRequestMessage<AthenaApiResponse<UserRegisterResponseDto>>;
}
