namespace Identity.Application.Dto.Output
{
    public class LoginResponseDto
    {
        public string? Token { get; set; }

        public int? ExpiresIn { get; set; }

        public string? Scope { get; set; }
    }
}
