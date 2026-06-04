using Identity.Application.Interfaces.Repositories;
using Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Repositories
{
    public class RolePermissionRepository(AppDbContext dbContext) : IRolePermissionRepository
    {
        public async Task AddAsync(List<RolePermissionEntity> rolePermissions)
        {
            await dbContext.RolePermissions.AddRangeAsync(rolePermissions);
        }

        public async Task<List<RolePermissionEntity>> FindByRoleId(Guid roleId)
        {
            return await dbContext.RolePermissions
                .Where(rolePermission => rolePermission.RoleId == roleId)
                .Include(rolePermission => rolePermission.Permission)
                .ToListAsync();
        }
    }
}
