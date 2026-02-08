using Identity.Application.Interfaces.Repositories;
using Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Repositories
{
    public class UserPermissionRepository(AppDbContext dbContext) : IUserPermissionRepository
    {
        public async Task<List<UserPermissionEntity>> GetAllPermissions(string sub)
        {
            var users = await dbContext.UserPermissions
                .Where(up => up.User.Sub == sub)
                .Include(up => up.Permission)
                .ToListAsync();

            return users;
        }

        public bool GrantPermission(Guid userId, string code, bool granted)
        {
            var permission = dbContext.Permissions.Where(p => p.Code == code).FirstOrDefault() ?? throw new Exception("Permission not found");

            if (permission == null) return false;

            var userPermission = dbContext.UserPermissions
                .Where(up => up.UserId == userId && up.PermissionId == permission.Id)
                .FirstOrDefault();

            if (userPermission == null) return false;

            userPermission.IsGranted = granted;

            dbContext.SaveChanges();

            return true;
        }
    }
}