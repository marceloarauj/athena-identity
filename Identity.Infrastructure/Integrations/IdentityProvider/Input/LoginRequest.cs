using System.Text.Json.Serialization;

namespace Identity.Infrastructure.Integrations.IdentityProvider.Input
{
    public record LoginRequest
    {
        [JsonPropertyName("client_id")]
        public required string ClientId { get; set; }

        [JsonPropertyName("client_secret")]
        public string? ClientSecret { get; set; }

        [JsonPropertyName("grant_type")]
        public required string GrantType { get; set; }

        [JsonPropertyName("username")]
        public string? Username { get; set; }

        [JsonPropertyName("password")]
        public string? Password { get; set; }
    }
}
