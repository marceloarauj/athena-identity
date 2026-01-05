namespace Identity.Application.Dto.Output
{
    public class UserPermissionResponseDto
    {
        public required string Code { get; set; }
        public required string Description { get; set; }
        public bool IsGranted { get; set; }
    }
}