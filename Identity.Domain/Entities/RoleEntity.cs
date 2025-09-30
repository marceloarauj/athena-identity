namespace Identity.Domain.Entities
{
    public class RoleEntity : BaseEntity
    {
        public required string Name { get; set; }
        public required string Description { get; set; }
    }
}
