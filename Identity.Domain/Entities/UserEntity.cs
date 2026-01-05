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
        public required string Sub { get; set; }

        [Column("institution_id")]
        [ForeignKey("InstitutionEntity")]
        public Guid InstitutionId { get; set; }

        [Column("role_id")]
        [ForeignKey("RoleEntity")]
        public Guid RoleId { get; set; }
        public required RoleEntity RoleEntity { get; set; }
        public required InstitutionEntity InstitutionEntity { get; set; }
        public required List<UserPermissionEntity> UserPermissions { get; set; }
    }
}
