using System.Security.Claims;
using System.Text;
using Identity.Application.Dto.Input;
using Identity.Application.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using Identity.Application.Dto.Output;
using Microsoft.Extensions.Options;
using Identity.Application.Options;

namespace Identity.Application.Applications
{
    public class AuthenticationApplication(IIdentityProvider identityProvider, IOptions<IdentityOptions> options)
    {
        private readonly IdentityOptions _options = options.Value;

        public async Task Authenticate(LoginRequestDto login)
        {
            var token = await identityProvider.UserAuthentication(login) ?? throw new Exception("Authentication failed");

            GenerateEnrichedJwtToken(token);
        }

        private void GenerateEnrichedJwtToken(LoginResponseDto login)
        {
            var permissions = new List<string>
            {
                "read",
                "write",
                "delete"
            };

            var key = Encoding.ASCII.GetBytes(_options.Key); 

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(JwtRegisteredClaimNames.Sub, "user_id"),
                new(JwtRegisteredClaimNames.Iat, DateTime.UtcNow.ToString(), ClaimValueTypes.Integer64)
            };

            claims.AddRange(permissions.Select(permission => new Claim("permission", permission)));

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(_options.ExpiresIn),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = _options.Issuer,
                Audience = "sua-audience" //todo: ajustar audience
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var response = tokenHandler.WriteToken(token);
            
            //return response;
        }
        
    }
}
