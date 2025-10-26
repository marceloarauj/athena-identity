using System.ComponentModel.DataAnnotations.Schema;

namespace Identity.Domain.Entities
{
    [Table("user", Schema = Schemes.INSTITUTION)]
    public class UserEntity : BaseEntity
    {
        [Column("institution_id")]
        [ForeignKey("InstitutionEntity")]
        public Guid InstitutionId { get; set; }

        [Column("sub")]
        public required string Sub { get; set; }

        [Column("role_id")]
        [ForeignKey("RoleEntity")]
        public Guid RoleId { get; set; }
        
        public RoleEntity? RoleEntity { get; set; }
        public InstitutionEntity? InstitutionEntity { get; set; }
        public List<UserPermissionEntity>? UserPermissions { get; set; }
    }
}
