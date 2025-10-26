using Identity.Domain.Entities;

namespace Identity.Infrastructure.Seeds
{
    public class PermissionSeed : IDbSeed
    {
        public void Apply(AppDbContext context)
        {
            if (context.PermissionGroups.Any()) return;
            
            var permissionGroups = new List<PermissionGroupEntity>
            {
                new() {
                    Name = "User Management",
                    Description = "Permissions related to user management",
                    Permissions =
                    [
                        new PermissionEntity { Code = "CREATE_USER", Description = "Permission to create a new user" },
                        new PermissionEntity { Code = "EDIT_USER", Description = "Permission to edit an existing user" },
                        new PermissionEntity { Code = "DELETE_USER", Description = "Permission to delete a user" },
                        new PermissionEntity { Code = "VIEW_USER", Description = "Permission to view users" }
                    ]
                },
                new() {
                    Name = "Institution",
                    Description = "Permissions related to institution management",
                    Permissions =
                    [
                        new PermissionEntity { Code = "CREATE_INSTITUTION", Description = "Permission to create a new institution" },
                        new PermissionEntity { Code = "EDIR_INSTITUTION", Description = "Permission to edit an existing institution" },
                        new PermissionEntity { Code = "DELETE_INSTITUTION", Description = "Permission to delete an institution" },
                        new PermissionEntity { Code = "VIEW_INSTITUTION", Description = "Permission to view institutions" }
                    ]
                }
            };
            
            context.PermissionGroups.AddRange(permissionGroups);
            context.SaveChanges();
        }
    }
}
