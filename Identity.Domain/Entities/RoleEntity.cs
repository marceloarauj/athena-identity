using System.ComponentModel.DataAnnotations.Schema;

namespace Identity.Domain.Entities
{
    [Table("role", Schema = Schemes.SECURITY)]
    public class RoleEntity : BaseEntity
    {
        [Column("name")]
        public required string Name { get; set; }

        [Column("description")]
        public required string Description { get; set; }
        public List<UserEntity>? Users { get; set; }
    }
}
