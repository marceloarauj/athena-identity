using Identity.Tests.Helpers;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;

namespace Identity.Tests.Controllers
{
    public class CreateRoleAuthorizationTests(RoleApiFactory factory) : IClassFixture<RoleApiFactory>
    {
        private readonly HttpClient _client = factory.CreateClient();

        [Fact]
        public async Task CreateRole_WithPermission_Returns201()
        {
            var token = TokenHelper.GenerateToken([new Claim("permission", "CREATE_ROLE")]);
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _client.PostAsJsonAsync("/api/role", new
            {
                Name = "Admin",
                Description = "Admin role",
                PermissionCodes = Array.Empty<string>()
            });

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task CreateRole_WithoutPermission_ReturnsForbidden()
        {
            var token = TokenHelper.GenerateToken(); // authenticated but no "CREATE_ROLE" claim
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _client.PostAsJsonAsync("/api/role", new
            {
                Name = "Admin",
                Description = "Admin role",
                PermissionCodes = Array.Empty<string>()
            });

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task CreateRole_Unauthenticated_ReturnsUnauthorized()
        {
            var response = await _client.PostAsJsonAsync("/api/role", new
            {
                Name = "Admin",
                Description = "Admin role",
                PermissionCodes = Array.Empty<string>()
            });

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}
