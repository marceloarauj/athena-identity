using Identity.Domain.Entities;

namespace Identity.Infrastructure.Seeds
{
    public class PermissionSeed : IDbSeed
    {
        public int Order => 2;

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
                ]),
                ("Screen Access", "Permissions to access screens and UI features",
                [
                    ("SHOW_IA_ASSISTANT",             "Show AI assistant button"),
                    ("SCREEN_HOME_PUBLISH_MESSAGE",   "Publish messages on home feed"),
                    ("SHOW_SCREEN_CALENDAR",          "Access calendar screen"),
                    ("SHOW_SCREEN_SCORE",             "Access grades screen"),
                    ("SHOW_SCREEN_PARENTAL_CONTROL",  "Access parental control screen"),
                    ("SHOW_SCREEN_PAYMENTS",          "Access payments screen"),
                    ("SHOW_SCREEN_NOTIFICATIONS",     "Access notifications screen"),
                    ("SHOW_SCREEN_EVENTS",            "Access events screen"),
                    ("CREATE_EVENT",                  "Create events"),
                    ("SHOW_SCREEN_DISCIPLINE",        "Access disciplines screen"),
                    ("CREATE_DISCIPLINE",             "Create disciplines"),
                    ("UPDATE_DISCIPLINE",             "Update disciplines"),
                    ("DELETE_DISCIPLINE",             "Delete disciplines"),
                    ("UPDATE_DISCIPLINE_TOPICS",      "Update discipline topics"),
                    ("SHOW_SCREEN_CLASS",             "Access class setup screen"),
                    ("CREATE_CLASS",                  "Create classes"),
                    ("UPDATE_CLASS",                  "Update classes"),
                    ("DELETE_CLASS",                  "Delete classes"),
                    ("SHOW_SCREEN_INSTITUTIONAL",     "Access institutional screen"),
                    ("SHOW_SCREEN_SUPPORT",           "Access support screen"),
                    ("OPEN_SUPPORT_TICKET",           "Open support tickets"),
                    ("SHOW_SCREEN_USERS",             "Access users management screen"),
                    ("UPDATE_USER",                   "Update users"),
                    ("SHOW_SCREEN_SETTINGS",          "Access settings screen")
                ])
            };

            foreach (var (name, description, permissions) in groups)
            {
                var group = context.PermissionGroups.FirstOrDefault(g => g.Name == name);

                if (group == null)
                {
                    group = new PermissionGroupEntity { Name = name, Description = description };
                    context.PermissionGroups.Add(group);
                    context.SaveChanges();
                }

                foreach (var (code, permDesc) in permissions)
                {
                    var exists = context.Permissions
                        .Any(p => p.Code == code && p.PermissionGroupEntityId == group.Id);

                    if (!exists)
                    {
                        context.Permissions.Add(new PermissionEntity
                        {
                            Code = code,
                            Description = permDesc,
                            PermissionGroupEntityId = group.Id
                        });
                    }
                }
            }

            context.SaveChanges();
        }
    }
}
