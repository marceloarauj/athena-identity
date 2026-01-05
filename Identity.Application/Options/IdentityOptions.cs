namespace Identity.Application.Options
{
    public class IdentityOptions
    {
        public string Issuer { get; set; } = null!;
        public string Key { get; set; } = null!;
        public string Audience { get; set; } = null!;
        public int ExpiresIn { get; set; } = 30;
    }
}