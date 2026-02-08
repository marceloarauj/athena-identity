using AthenaUnionLibrary.ApiResponse;
using Identity.Application.Dto.Input;
using MediatR;

namespace Identity.Application.Commands
{
    public record UserRegisterCommand(UserRegisterDto Dto) : IRequest<AthenaApiResponse<UserRegisterResponseDto>>;
}
