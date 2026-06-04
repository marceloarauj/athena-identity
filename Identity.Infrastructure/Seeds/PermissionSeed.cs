using Identity.Domain.Entities;

namespace Identity.Infrastructure.Seeds
{
    public class PermissionSeed : IDbSeed
    {
        public void Apply(AppDbContext context)
        {
            var groups = new List<(string Name, string Description, List<(string Code, string Description)> Permissions)>
            {
                ("User Management", "Permissions related to user management",
                [
                    ("CREATE_USER",        "Permission to create a new user"),
                    ("EDIT_USER",          "Permission to edit an existing user"),
                    ("DELETE_USER",        "Permission to delete a user"),
                    ("VIEW_USER",          "Permission to view users")
                ]),
                ("Institution", "Permissions related to institution management",
                [
                    ("CREATE_INSTITUTION", "Permission to create a new institution"),
                    ("EDIT_INSTITUTION",   "Permission to edit an existing institution"),
                    ("DELETE_INSTITUTION", "Permission to delete an institution"),
                    ("VIEW_INSTITUTION",   "Permission to view institutions")
                ]),
                ("Student Management", "Permissions related to student management",
                [
                    ("CREATE_STUDENT",     "Permission to create a new student"),
                    ("EDIT_STUDENT",       "Permission to edit an existing student"),
                    ("DELETE_STUDENT",     "Permission to delete a student"),
                    ("VIEW_STUDENT",       "Permission to view students")
                ])
            };

            foreach (var (name, description, permissions) in groups)
            {
                if (context.PermissionGroups.Any(permissionGroup => permissionGroup.Name == name)) continue;

                var group = new PermissionGroupEntity
                {
                    Name = name,
                    Description = description,
                    Permissions = [.. permissions.Select(permission => new PermissionEntity
                    {
                        Code = permission.Code,
                        Description = permission.Description
                    })]
                };

                context.PermissionGroups.Add(group);
            }

            context.SaveChanges();
        }
    }
}
