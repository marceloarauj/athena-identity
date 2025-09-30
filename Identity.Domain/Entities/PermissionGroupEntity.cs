namespace Identity.Domain.Entities
{
    public class PermissionGroupEntity : BaseEntity
    {
        public required string Description { get; set; }
        public List<PermissionEntity>? Permissions { get; set; }
    }
}
