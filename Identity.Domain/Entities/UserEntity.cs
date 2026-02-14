using System.ComponentModel.DataAnnotations.Schema;

namespace Identity.Domain.Entities
{
    [Table("user", Schema = Schemes.INSTITUTION)]
    public class UserEntity : BaseEntity
    {
        [Column("first_name")]
        public required string FirstName { get; set; }

        [Column("last_name")]
        public required string LastName { get; set; }

        [Column("email")]
        public required string Email { get; set; }

        [Column("password")]
        public required string Password { get; set; }

        [Column("sub")]
        public string? Sub { get; set; }

        [Column("institution_id")]
        [ForeignKey("InstitutionEntity")]
        public Guid InstitutionId { get; set; }

        [Column("role_id")]
        [ForeignKey("RoleEntity")]
        public Guid RoleId { get; set; }
        public RoleEntity? RoleEntity { get; set; }
        public InstitutionEntity? InstitutionEntity { get; set; }
        public List<UserPermissionEntity>? UserPermissions { get; set; }
    }
}
