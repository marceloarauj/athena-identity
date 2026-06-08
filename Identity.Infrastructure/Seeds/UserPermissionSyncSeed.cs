using Identity.Domain.Entities;

namespace Identity.Infrastructure.Seeds
{
    public class UserPermissionSyncSeed : IDbSeed
    {
        public int Order => 3;

        public void Apply(AppDbContext context)
        {
            var allPermissions = context.Permissions.ToList();
            var allUsers = context.Users.ToList();

            foreach (var user in allUsers)
            {
                foreach (var permission in allPermissions)
                {
                    var exists = context.UserPermissions
                        .Any(up => up.UserId == user.Id && up.PermissionId == permission.Id);

                    if (!exists)
                    {
                        context.UserPermissions.Add(new UserPermissionEntity
                        {
                            UserId = user.Id,
                            PermissionId = permission.Id,
                            IsGranted = false
                        });
                    }
                }
            }

            context.SaveChanges();
        }
    }
}
