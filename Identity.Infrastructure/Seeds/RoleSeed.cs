using Identity.Domain.Entities;

namespace Identity.Infrastructure.Seeds
{
    public class RoleSeed : IDbSeed
    {
        public int Order => 1;

        public void Apply(AppDbContext context)
        {
            var roles = new[]
            {
                ("Admin",   "Administrator with full access"),
                ("User",    "Regular user with limited access"),
                ("Manager", "Manager with elevated access")
            };

            foreach (var (name, description) in roles)
            {
                if (!context.Roles.Any(r => r.Name == name))
                {
                    context.Roles.Add(new RoleEntity { Name = name, Description = description });
                }
            }

            context.SaveChanges();
        }
    }
}
