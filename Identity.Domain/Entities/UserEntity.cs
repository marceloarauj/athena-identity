namespace Identity.Domain.Entities
{
    public class UserEntity : BaseEntity
    {
        public long ApplicationId { get; set; }
        public required string IdentityKey {  get; set; }
    }
}
