using System.ComponentModel.DataAnnotations.Schema;

namespace Identity.Domain.Entities
{
    [Table("role_permission_preset", Schema = Schemes.SECURITY)]
    public class RolePermissionEntity : BaseEntity
    {
        [Column("role_id")]
        [ForeignKey("Role")]
        public Guid RoleId { get; set; }

        [Column("permission_id")]
        [ForeignKey("Permission")]
        public Guid PermissionId { get; set; }

        public RoleEntity? Role { get; set; }
        public PermissionEntity? Permission { get; set; }
    }
}
