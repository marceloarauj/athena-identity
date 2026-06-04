using AthenaUnionLibrary.ApiResponse;
using Identity.Application.Commands;
using Identity.Application.Dto.Output;
using Identity.Application.Interfaces.Repositories;
using Identity.Application.Interfaces.Services;
using Identity.Application.Options;
using Identity.Domain.Entities;
using Mediator.Mediator;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Identity.Application.Handlers
{
    public class UserAuthenticateHandler
    (
        IIdentityProvider identityProvider,
        IUnitOfWork unitOfWork,
        IOptions<IdentityOptions> options
    ) : IMessageHandler<UserAuthenticateCommand, AthenaApiResponse<LoginResponseDto>>
    {
        private readonly IdentityOptions _options = options.Value;

        public async Task<AthenaApiResponse<LoginResponseDto>> Handle(UserAuthenticateCommand request, CancellationToken cancellationToken)
        {
            var token = await identityProvider.UserAuthentication(request.Dto);

            if (token is null) return AthenaApiResponse<LoginResponseDto>.Fail("Authentication failed");

            var user = await unitOfWork.UserRepository.GetByEmailAsync(request.Dto.Email);

            if (user is null) return AthenaApiResponse<LoginResponseDto>.Fail("User not found");

            var permissions = await unitOfWork.UserPermissionRepository.GetAllPermissionsByUserIdAsync(user.Id);

            var enrichedToken = GenerateEnrichedJwtToken(user.Sub ?? user.Id.ToString(), permissions);

            return AthenaApiResponse<LoginResponseDto>.Ok(enrichedToken);
        }

        private LoginResponseDto GenerateEnrichedJwtToken(string sub, List<UserPermissionEntity> permissions)
        {
            var key = Encoding.ASCII.GetBytes(_options.Key);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(JwtRegisteredClaimNames.Sub, sub),
                new(JwtRegisteredClaimNames.Iat, DateTime.UtcNow.ToString(), ClaimValueTypes.Integer64)
            };

            claims.AddRange(permissions.Where(p => p.IsGranted).Select(permission => new Claim("permission", permission.Permission.Code)));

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
