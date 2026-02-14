namespace Identity.Application.Dto.Input
{
    public class CreateRoleDto
    {
        public required string Name { get; set; }
        public required string Description { get; set; }
        public List<string> PermissionCodes { get; set; } = [];
    }
}
