using Identity.Domain.Entities;

namespace Identity.Infrastructure.Seeds
{
    public class RoleSeed : IDbSeed
    {
        public void Apply(AppDbContext context)
        {
            if (context.Roles.Any()) return;

            var roles = new List<RoleEntity>
            {
                new () { Name = "Admin", Description = "Administrator with full access" },
                new () { Name = "User", Description = "Regular user with limited access" },
                new () { Name = "Manager", Description = "Manager with elevated access" }
            };

            context.Roles.AddRange(roles);
            context.SaveChanges();
        } 
    }
}
