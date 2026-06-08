namespace Identity.Infrastructure.Seeds
{
    public interface IDbSeed
    {
        int Order { get; }
        void Apply(AppDbContext context);
    }
}
