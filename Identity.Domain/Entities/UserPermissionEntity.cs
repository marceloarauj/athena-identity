using System.ComponentModel.DataAnnotations.Schema;

namespace Identity.Domain.Entities
{
    [Table("user_permission", Schema = Schemes.SECURITY)]
    public class UserPermissionEntity : BaseEntity
    {
        [Column("user_id")]
        [ForeignKey("User")]
        public required Guid UserId { get; set; }

        [Column("permission_id")]
        [ForeignKey("Permission")]
        public required Guid PermissionId { get; set; }

        [Column("is_granted")]
        public bool IsGranted { get; set; }

        public  UserEntity? User { get; set; }
        public  PermissionEntity? Permission { get; set; }

        public void GrantPermission()
        {
            IsGranted = true;
        }

        public void RevokePermission()
        {
            IsGranted = false;
        }
    }
}