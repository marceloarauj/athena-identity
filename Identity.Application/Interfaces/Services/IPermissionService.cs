using Identity.Domain.Entities;

namespace Identity.Application.Interfaces.Services
{
    public interface IPermissionService
    {
        Task CreateInitialPermissions(UserEntity user);
        Task CreateAllPermissions(UserEntity user);
    }
}
