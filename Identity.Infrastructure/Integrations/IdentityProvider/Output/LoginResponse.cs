using System.Text.Json.Serialization;

namespace Identity.Infrastructure.Integrations.IdentityProvider.Output
{
    public class LoginResponse
    {
        [JsonPropertyName("access_token")]
        public string? Token { get; set; }

        [JsonPropertyName("expires_in")]
        public int? ExpiresIn { get; set; }

        [JsonPropertyName("scope")]
        public string? Scope { get; set; }

        [JsonPropertyName("refresh_token")]
        public string? RefreshToken { get; set; }  
    }
}
