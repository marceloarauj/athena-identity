using AutoMapper;
using Identity.Application.Dto.Input;
using Identity.Application.Dto.Output;
using Identity.Application.Interfaces;
using Identity.Infrastructure.IdentityProvider.Input;
using Identity.Infrastructure.IdentityProvider.Output;
using Identity.Infrastructure.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using AthenaUnionLibrary.Requests;

namespace Identity.Infrastructure.IdentityProvider
{
    public class KeyCloakService
    (
        HttpClient httpClient, 
        IOptions<KeyCloakOptions> options, 
        ILogger<KeyCloakService> logger,
        IMapper mapper
    ) : IIdentityProvider
    {
        private readonly HttpClient _httpClient = httpClient;
        private readonly KeyCloakOptions _options = options.Value;

        public async Task<LoginResponseDto?> AdminAuthentication()
        {
            var realmUrl = string.Format(_options.TokenUrl, _options.Realm);
            string url = $"{_options.BaseUrl}/{realmUrl}";

            var login = new LoginRequest 
            { 
                ClientId = _options.ClientId,
                GrantType = "password",
                Username = _options.AdminLogin,
                Password = _options.AdminPassword,
            };
            
            var response = await _httpClient.PostFormUrlEncoded<LoginRequest, LoginResponse>(url, login);

            if (!response.Success)
            {
                logger.LogError("Failed to request AdminAuthentication {error}", response.Error);
                return null;
            }

            return mapper.Map<LoginResponseDto?>(response);
        }

        public async Task<LoginResponseDto?> UserAuthentication(LoginRequestDto dto)
        {
            var realmUrl = string.Format(_options.TokenUrl, _options.Realm);
            string url = $"{_options.BaseUrl}/{realmUrl}";

            var login = new LoginRequest
            {
                ClientId = _options.ClientId,
                GrantType = "password",
                Username = dto.Username,
                Password = dto.Password
            };

            var response = await _httpClient.PostFormUrlEncoded<LoginRequest, LoginResponse>(url, login);

            if (!response.Success)
            {
                logger.LogError("Failed to request AdminAuthentication {error}", response.Error);
                return null;
            }

            return mapper.Map<LoginResponseDto?>(response);
        }

        public async Task<LoginResponseDto?> SystemAuthentication()
        {
            var realmUrl = string.Format(_options.TokenUrl, _options.Realm);
            string url = $"{_options.BaseUrl}/{realmUrl}";

            var login = new LoginRequest
            {
                ClientId = _options.ClientId,
                ClientSecret = _options.ClientSecret,
                GrantType = "client_credentials"
            };

            var response = await _httpClient.PostFormUrlEncoded<LoginRequest, LoginResponse>(url, login);

            return mapper.Map<LoginResponseDto?>(response);
        }
    }
}
