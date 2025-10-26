using System.ComponentModel.DataAnnotations.Schema;

namespace Identity.Domain.Entities
{
    [Table("permission_group", Schema = Schemes.SECURITY)]
    public class PermissionGroupEntity : BaseEntity
    {
        [Column("name")]
        public required string Name { get; set; }

        [Column("description")]
        public required string Description { get; set; }

        public List<PermissionEntity>? Permissions { get; set; }
    }
}
