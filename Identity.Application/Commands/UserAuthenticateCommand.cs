using AthenaUnionLibrary.ApiResponse;
using Identity.Application.Dto.Input;
using Identity.Application.Dto.Output;
using MediatR;

namespace Identity.Application.Commands
{
    public record UserAuthenticateCommand(LoginRequestDto Dto) : IRequest<AthenaApiResponse<LoginResponseDto>>;
}
