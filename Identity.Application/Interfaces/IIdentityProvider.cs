using Identity.Application.Dto.Input;
using Identity.Application.Dto.Output;

namespace Identity.Application.Interfaces
{
    public interface IIdentityProvider
    {
        Task<LoginResponseDto?> AdminAuthentication();
        Task<LoginResponseDto?> UserAuthentication(LoginRequestDto dto);
    }
}
