namespace Identity.Application.Dto.Output
{
    public class CreateRoleResponseDto
    {
        public required Guid Id { get; set; }
        public required string Name { get; set; }
    }
}
