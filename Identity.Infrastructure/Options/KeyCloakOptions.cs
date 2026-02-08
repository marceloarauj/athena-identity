namespace Identity.Infrastructure.Options
{
    public class KeyCloakOptions
    {
        public required string BaseUrl { get; set; }
        public required string TokenUrl { get; set; }
        public required string RegisterUrl { get; set; }
        public required string ClientId { get; set; }
        public required string ClientIdPublic { get; set; }
        public required string ClientSecret { get; set; }
        public required string ClientSecretPublic { get; set; }
        public required string Realm { get; set; }
    }
}
