using System.Text.Json.Serialization;

namespace Identity.Infrastructure.Integrations.IdentityProvider.Input
{
    public class UserRegisterRequest
    {
        [JsonPropertyName("username")]
        public required string UserName { get; set; }

        [JsonPropertyName("firstName")]
        public required string FirstName { get; set; }

        [JsonPropertyName("lastName")]
        public required string LastName { get; set; }

        [JsonPropertyName("email")]
        public required string Email { get; set; }

        [JsonPropertyName("enabled")]
        public bool Enabled { get; set; } = true;

        [JsonPropertyName("emailVerified")]
        public bool EmailVerified { get; set; } = true;
    }
}
