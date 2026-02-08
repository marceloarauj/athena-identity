using Identity.Domain.Entities;

namespace Identity.Application.Interfaces.Repositories
{
    public interface IUserPermissionRepository
    {
        Task<List<UserPermissionEntity>> GetAllPermissions(string sub);
    }
}