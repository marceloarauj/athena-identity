namespace Identity.Application.Dto.Input
{
    public class CreateRoleDto
    {
        public required string Name { get; set; }
        public List<string> Permissions { get; set; } = [];
    }
}
