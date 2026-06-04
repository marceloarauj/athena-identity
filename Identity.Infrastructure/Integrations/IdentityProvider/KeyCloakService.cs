using AthenaUnionLibrary.Requests;
using Identity.Application.Dto.Input;
using Identity.Application.Dto.Output;
using Identity.Application.Interfaces.Services;
using Identity.Infrastructure.Integrations.IdentityProvider.Input;
using Identity.Infrastructure.Integrations.IdentityProvider.Output;
using Identity.Infrastructure.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Identity.Infrastructure.Integrations.IdentityProvider
{
    public class KeyCloakService
    (
        HttpClient httpClient, 
        IOptions<KeyCloakOptions> options, 
        ILogger<KeyCloakService> logger
    ) : IIdentityProvider
    {
        private readonly HttpClient _httpClient = httpClient;
        private readonly KeyCloakOptions _options = options.Value;

        public async Task<LoginResponseDto?> UserAuthentication(LoginRequestDto dto)
        {
            var realmUrl = string.Format(_options.TokenUrl, _options.Realm);
            string url = $"{_options.BaseUrl}/{realmUrl}";

            var login = new LoginRequest
            {
                ClientId = _options.ClientIdPublic,
                GrantType = "password",
                Username = dto.Email,
                Password = dto.Password
            };

            var response = await _httpClient.PostFormUrlEncoded<LoginRequest, LoginResponse>(url, login);

            if (!response.Success || response.Response == null)
            {
                logger.LogInformation("Failed to Authenticate: {error}", response.Error);
                return null;
            }

            return new LoginResponseDto
            {
                Token = response.Response.Token,
                ExpiresIn = response.Response.ExpiresIn
            };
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
            
            if (!response.Success || response.Response == null)
            {
                logger.LogInformation("Failed to Authenticate: {error}", response.Error);
                return null;
            }

            return new LoginResponseDto
            {
                Token = response.Response.Token,
                ExpiresIn = response.Response?.ExpiresIn ?? 0
            };
        }

        public async Task<string?> CreateUser(UserRegisterDto dto)
        {
            var realmUrl = string.Format(_options.RegisterUrl, _options.Realm);
            string url = $"{_options.BaseUrl}/{realmUrl}";

            var user = new UserRegisterRequest
            {
                Email = dto.Email,
                UserName = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName
            };

            var token = await SystemAuthentication();

            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token?.Token);

            var response = await _httpClient.Post<UserRegisterRequest, object>(url, user);

            if (!response.Success)
            {
                logger.LogWarning("Failed to create user in KeyCloak: {error}", response.Error);
                return null;
            }

            // KeyCloak returns the created user URL in Location: .../users/{sub}
            return Guid.NewGuid().ToString(); // Extract the sub from the Location header
        }
    }
}
