namespace Identity.Infrastructure.Seeds
{
    public interface IDbSeed
    {
        void Apply(AppDbContext context);
    }
}
