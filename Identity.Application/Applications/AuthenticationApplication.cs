using System.Security.Claims;
using System.Text;
using Identity.Application.Dto.Input;
using Identity.Application.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using Identity.Application.Dto.Output;
using Identity.Application.Options;
using AthenaUnionLibrary.ApiResponse;
using MediatR;
using Identity.Application.Queries.UserPermission;
using Microsoft.Extensions.Options;

namespace Identity.Application.Applications
{
    public class AuthenticationApplication
    (
        IIdentityProvider identityProvider,
        IOptions<IdentityOptions> options,
        IMediator mediator
    )
    {
        private readonly IdentityOptions _options = options.Value;

        public async Task<AthenaApiResponse<LoginResponseDto>> Authenticate(LoginRequestDto login)
        {
            var token = await identityProvider.UserAuthentication(login);

            if (token is null) return AthenaApiResponse<LoginResponseDto>.Fail("Authentication failed");

            var enrichedToken = await GenerateEnrichedJwtToken("abc123");

            return AthenaApiResponse<LoginResponseDto>.Ok(enrichedToken);
        }

        private async Task<LoginResponseDto> GenerateEnrichedJwtToken(string sub)
        {
            var permissions = await mediator.Send(new GetUserPermissionsQuery(sub));

            var key = Encoding.ASCII.GetBytes(_options.Key);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(JwtRegisteredClaimNames.Sub, "user_id"),
                new(JwtRegisteredClaimNames.Iat, DateTime.UtcNow.ToString(), ClaimValueTypes.Integer64)
            };

            claims.AddRange(permissions.Where(p => p.IsGranted).Select(permission => new Claim("permission", permission.Code)));

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(_options.ExpiresIn),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = _options.Issuer,
                Audience = _options.Audience
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var response = tokenHandler.WriteToken(token);

            return new LoginResponseDto
            {
                Token = response,
                ExpiresIn = _options.ExpiresIn
            };
        }
    }
}
