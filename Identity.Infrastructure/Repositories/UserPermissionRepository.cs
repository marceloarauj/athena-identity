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
                .Where(userPermission => userPermission.User.Sub == sub)
                .Include(userPermission => userPermission.Permission)
                .ToListAsync();

            return users;
        }

        public async Task<List<UserPermissionEntity>> GetAllPermissionsByUserIdAsync(Guid userId)
        {
            return await dbContext.UserPermissions
                .Where(userPermission => userPermission.UserId == userId)
                .Include(userPermission => userPermission.Permission)
                .ToListAsync();
        }

        public async Task AddRangeAsync(List<UserPermissionEntity> permissions)
        {
            await dbContext.UserPermissions.AddRangeAsync(permissions);
        }

        public async Task<UserPermissionEntity?> GetByUserAndCodeAsync(Guid userId, string code)
        {
            return await dbContext.UserPermissions
                .Where(userPermission => userPermission.UserId == userId && userPermission.Permission!.Code == code)
                .Include(userPermission => userPermission.Permission)
                .FirstOrDefaultAsync();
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