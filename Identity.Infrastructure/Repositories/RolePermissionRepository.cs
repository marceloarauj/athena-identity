using Identity.Application.Interfaces.Repositories;
using Identity.Domain.Entities;

namespace Identity.Infrastructure.Repositories
{
    public class RolePermissionRepository(AppDbContext dbContext) : IRolePermissionRepository
    {
        public async Task AddAsync(List<RolePermissionEntity> rolePermissions)
        {
            await dbContext.RolePermissions.AddRangeAsync(rolePermissions);
        }
    }
}
