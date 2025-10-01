using Identity.Application.Dto.Input;
using Identity.Application.Dto.Output;

namespace Identity.Application.Interfaces
{
    public interface IIdentityProvider
    {
        Task<LoginResponseDto?> UserAuthentication(LoginRequestDto dto);
        Task<LoginResponseDto?> SystemAuthentication();
    }
}
