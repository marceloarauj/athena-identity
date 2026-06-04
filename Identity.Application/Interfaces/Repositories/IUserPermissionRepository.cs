using Identity.Domain.Entities;

namespace Identity.Application.Interfaces.Repositories
{
    public interface IUserPermissionRepository
    {
        Task<List<UserPermissionEntity>> GetAllPermissions(string sub);
        Task<List<UserPermissionEntity>> GetAllPermissionsByUserIdAsync(Guid userId);
        Task AddRangeAsync(List<UserPermissionEntity> permissions);
        Task<UserPermissionEntity?> GetByUserAndCodeAsync(Guid userId, string code);
    }
}