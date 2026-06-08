using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Identity.Infrastructure
{
    public static class AppDbSeeder
    {
        public static void ApplySeeds(IServiceProvider provider)
        {
            var assembly = typeof(AppDbContext).Assembly;

            var seedTypes = assembly.GetTypes()
                .Where(t => typeof(Seeds.IDbSeed).IsAssignableFrom(t)
                            && !t.IsInterface
                            && !t.IsAbstract
                            && t.Namespace == "Identity.Infrastructure.Seeds")
                .ToList();

            using var scope = provider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            context.Database.Migrate();

            foreach (var seedType in seedTypes.OrderBy(t => ((Seeds.IDbSeed)Activator.CreateInstance(t)!).Order))
            {
                var seed = (Seeds.IDbSeed)Activator.CreateInstance(seedType)!;
                seed.Apply(context);
            }
        }
    }
}
