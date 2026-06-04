namespace Identity.Application.Dto.Input
{
    public class RegisterAdminUserDto
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required Guid InstitutionId { get; set; }
    }
}
