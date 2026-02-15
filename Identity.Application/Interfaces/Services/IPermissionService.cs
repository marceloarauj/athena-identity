using Identity.Domain.Entities;

namespace Identity.Application.Interfaces.Services
{
    public interface IPermissionService
    {
        Task<List<UserPermissionEntity>> CreateInitialPermissions(UserEntity user);
    }
}
