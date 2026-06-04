using Identity.Application.Dto.Input;
using Identity.Application.Dto.Output;

namespace Identity.Application.Interfaces.Services
{
    public interface IIdentityProvider
    {
        Task<LoginResponseDto?> UserAuthentication(LoginRequestDto dto);
        Task<LoginResponseDto?> SystemAuthentication();
        Task<string?> CreateUser(UserRegisterDto dto);
    }
}
