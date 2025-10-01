using Identity.Application.Dto.Input;
using Identity.Application.Interfaces;

namespace Identity.Application.Applications
{
    public class AuthenticationApplication(IIdentityProvider identityProvider)
    {
        public async Task Authenticate(LoginRequestDto login)
        {
            await identityProvider.SystemAuthentication();
            //await identityProvider.UserAuthentication(login);
        }
    }
}
