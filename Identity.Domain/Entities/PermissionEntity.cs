namespace Identity.Domain.Entities
{
    public class PermissionEntity : BaseEntity
    {
        public required string Code { get; set; }
        public required string Description { get; set; }
        public required long PermissionGroupEntityId { get; set; }
        public required PermissionGroupEntity PermissionGroupEntity { get; set; }
    }
}
