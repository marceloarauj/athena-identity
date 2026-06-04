using AthenaUnionLibrary.ApiResponse;
using Identity.Application.Dto.Input;
using Mediator.Mediator;

namespace Identity.Application.Commands
{
    public record UserRegisterCommand(UserRegisterDto Dto) : IRequestMessage<AthenaApiResponse<UserRegisterResponseDto>>;
}
