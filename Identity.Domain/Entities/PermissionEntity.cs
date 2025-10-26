using System.ComponentModel.DataAnnotations.Schema;

namespace Identity.Domain.Entities
{
    [Table("permission", Schema = Schemes.SECURITY)]
    public class PermissionEntity : BaseEntity
    {
        [Column("code")]
        public required string Code { get; set; }

        [Column("description")]
        public required string Description { get; set; }

        [Column("permission_group_id")]
        [ForeignKey("PermissionGroupEntity")]
        public Guid PermissionGroupEntityId { get; set; }

        public PermissionGroupEntity? PermissionGroupEntity { get; set; }
    }
}
