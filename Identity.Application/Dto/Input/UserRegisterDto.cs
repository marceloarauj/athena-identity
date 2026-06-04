using System;

namespace Identity.Application.Dto.Input
{
    public class UserRegisterDto
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required Guid RoleId { get; set; }
        public Guid InstitutionId { get; set; }
    }
}
