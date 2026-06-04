using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Identity.Tests.Helpers
{
    public static class TokenHelper
    {
        public const string TestKey = "test-identity-jwt-secret-key-at-least-32b!";
        public const string TestIssuer = "test-issuer";
        public const string TestAudience = "test-audience";

        public static string GenerateToken(IEnumerable<Claim>? claims = null)
        {
            var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(TestKey));
            var allClaims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, Guid.NewGuid().ToString()),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            if (claims != null)
                allClaims.AddRange(claims);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(allClaims),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature),
                Issuer = TestIssuer,
                Audience = TestAudience
            };

            var handler = new JwtSecurityTokenHandler();
            return handler.WriteToken(handler.CreateToken(tokenDescriptor));
        }
    }
}
