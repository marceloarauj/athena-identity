using Identity.Domain.Entities;

namespace Identity.Application.Interfaces.Repositories
{
    public interface IRolePermissionRepository
    {
        Task AddAsync(List<RolePermissionEntity> rolePermissions);
        Task<List<RolePermissionEntity>> FindByRoleId(Guid roleId);
    }
}
